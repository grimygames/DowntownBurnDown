using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;

public class PlayerHealth : MonoBehaviour
{
    // --- Player Stats & UI ---
    public float maxHealth = 100f;
    public float currentHealth;
    public float maxArmor = 100f;
    public float armorAmount = 0f;
    public float maxStamina = 100f;
    public float currentStamina = 100f;

    // --- Component & Object References ---
    public Image healthDisplayImage;
    public Slider staminaSlider;
    public Image staminaFillImage;
    public Image staminaSliderImage;
    public Canvas deathScreenCanvas;
    public GameObject armorEffectObject;
    public PostProcessVolume postProcessVolume;

    // --- Health Sprites ---
    public Sprite fullHealthNoArmorImage, fullHealthWithArmorImage;
    public Sprite threeQuartersHealthNoArmorImage, threeQuartersHealthWithArmorImage;
    public Sprite halfHealthNoArmorImage, halfHealthWithArmorImage;
    public Sprite quarterHealthNoArmorImage, quarterHealthWithArmorImage;
    public Sprite deadHealthImage;

    // --- Stamina UI ---
    public Color fullStaminaColor = Color.cyan;
    public Color lowStaminaColor = Color.grey;
    public Sprite fullStaminaImage, lowStaminaImage;

    // --- Internal State Variables ---
    private Rigidbody2D rb;
    private SpriteRenderer[] allPlayerSprites;
    private Color[] originalSpriteColors;
    private Coroutine flashCoroutine;
    private Vignette vignette;
    private Coroutine vignetteCoroutine;
    [HideInInspector]
    public bool isStaggered = false;

    // --- Effect Tuning ---
    [Tooltip("The vignette's max darkness when health is at zero.")]
    public float maxVignetteIntensity = 0.45f;
    [Tooltip("How long it takes for the vignette to fade in or out.")]
    public float vignetteFadeDuration = 1.0f;
	
	[Header("Camera Shake On Damage")]
	public CameraShake cameraShake; // Reference to the CameraShake script
	public float damageShakeMagnitude = 0.4f;
	public float damageShakeDuration = 0.15f;
	
	public bool isInvulnerable { get; private set; } = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentStamina = maxStamina;

        // --- Initialize Sprites for Flashing Effect ---
        InitializeSpriteRenderers();

        // --- Initialize Post-Processing Vignette ---
        if (postProcessVolume != null && postProcessVolume.profile.TryGetSettings(out Vignette outVignette))
        {
            vignette = outVignette;
            UpdateVignette(); // Set initial vignette based on health
        }

        // --- Initialize UI ---
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = currentStamina;
            staminaSlider.interactable = false;
        }
        UpdateHealthUI();
        UpdateStaminaUI();
        deathScreenCanvas.gameObject.SetActive(false);
        UpdateArmorEffect();
    }

    private void InitializeSpriteRenderers()
    {
        SpriteRenderer[] allRenderers = GetComponentsInChildren<SpriteRenderer>();
        List<SpriteRenderer> filteredSprites = new List<SpriteRenderer>();
        foreach (SpriteRenderer sprite in allRenderers)
        {
            if (!sprite.CompareTag("ExcludeFromFlash"))
            {
                filteredSprites.Add(sprite);
            }
        }
        allPlayerSprites = filteredSprites.ToArray();
        originalSpriteColors = new Color[allPlayerSprites.Length];
        for (int i = 0; i < allPlayerSprites.Length; i++)
        {
            originalSpriteColors[i] = allPlayerSprites[i].color;
        }
    }

    public void TakeDamage(float amount, Vector2 hitDirection)
    {
         if (isInvulnerable)
        {
            Debug.Log("Player is invulnerable. No damage taken.");
            return; // Exit the method immediately
        }
		
    // Check if camera shake intensity is high enough to be worth running
    if (SettingsManager.cameraShakeIntensity > 0.01f && cameraShake != null)
    {
        // Calculate the shake magnitude based on the player's setting (0% to 100%)
        float currentMagnitude = damageShakeMagnitude * SettingsManager.cameraShakeIntensity;

        // Start the shake with the adjusted magnitude
        cameraShake.StartShake(damageShakeDuration, currentMagnitude);
    }
	
		// Apply damage first to armor, then to health
        if (armorAmount > 0)
        {
            armorAmount -= amount;
            if (armorAmount < 0)
            {
                currentHealth += armorAmount; // Apply remaining damage to health
                armorAmount = 0;
            }
        }
        else
        {
            currentHealth -= amount;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();
        UpdateVignette(); // Update the vignette effect
        UpdateArmorEffect();

        if (currentHealth <= 0)
        {
            Die();
        }
        else if (hitDirection != Vector2.zero) // Apply knockback if not dead
        {
            rb.AddForce(-hitDirection.normalized * 50, ForceMode2D.Impulse);
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();
        UpdateVignette(); // Update the vignette effect
    }

    private void Die()
    {
        Debug.Log("Player died!");
        deathScreenCanvas.gameObject.SetActive(true);
        Time.timeScale = 0f; // Stop the game
    }
	
	public void ActivateInvulnerability(float duration)
    {
        StartCoroutine(InvulnerabilityCoroutine(duration));
    }

    public void UpdateVignette()
    {
        if (vignette == null) return;

        if (vignetteCoroutine != null)
        {
            StopCoroutine(vignetteCoroutine);
        }

        float healthPercent = currentHealth / maxHealth;
        float targetIntensity = (1.0f - healthPercent) * maxVignetteIntensity;

        vignetteCoroutine = StartCoroutine(FadeVignette(targetIntensity));
    }
	
	public IEnumerator InvulnerabilityCoroutine(float duration)
    {
        Debug.Log("Player is now INVULNERABLE.");
        isInvulnerable = true;
        
        // You could add a visual effect here, like making the player flash
        
        yield return new WaitForSeconds(duration);
        
        isInvulnerable = false;
        Debug.Log("Player is no longer invulnerable.");
        
        // End the visual effect here if you added one
    }

    public IEnumerator FadeVignette(float targetIntensity)
    {
        float startIntensity = vignette.intensity.value;
        float elapsedTime = 0f;

        while (elapsedTime < vignetteFadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float newIntensity = Mathf.Lerp(startIntensity, targetIntensity, elapsedTime / vignetteFadeDuration);
            vignette.intensity.value = newIntensity;
            yield return null;
        }
        vignette.intensity.value = targetIntensity;
    }

    public void TriggerStaggerAndFlash(Vector2 staggerDirection)
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(StaggerAndFlashRoutine(staggerDirection));
    }

    public IEnumerator StaggerAndFlashRoutine(Vector2 direction)
    {
        isStaggered = true;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction.normalized * 2f, ForceMode2D.Impulse);

        foreach (var sprite in allPlayerSprites) sprite.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        for (int i = 0; i < allPlayerSprites.Length; i++) allPlayerSprites[i].color = originalSpriteColors[i];

        isStaggered = false;
        flashCoroutine = null;
    }

    public void UseStamina(float amount)
    {
        currentStamina = Mathf.Clamp(currentStamina - amount, 0f, maxStamina);
        UpdateStaminaUI();
    }

    public void RecoverStamina(float amount)
    {
        currentStamina = Mathf.Clamp(currentStamina + amount, 0f, maxStamina);
        UpdateStaminaUI();
    }

    public void AddArmor(float armorValue)
    {
        armorAmount = Mathf.Clamp(armorAmount + armorValue, 0f, maxArmor);
        UpdateHealthUI();
        UpdateArmorEffect();
    }

    private void UpdateArmorEffect()
    {
        if (armorEffectObject != null)
        {
            armorEffectObject.SetActive(armorAmount > 0);
        }
    }

    public void UpdateHealthUI()
    {
        if (healthDisplayImage == null) return;

        float healthPercent = currentHealth / maxHealth;
        bool hasArmor = armorAmount > 0;

        if (healthPercent <= 0f) healthDisplayImage.sprite = deadHealthImage;
        else if (healthPercent > 0.9f) healthDisplayImage.sprite = hasArmor ? fullHealthWithArmorImage : fullHealthNoArmorImage;
        else if (healthPercent > 0.6f) healthDisplayImage.sprite = hasArmor ? threeQuartersHealthWithArmorImage : threeQuartersHealthNoArmorImage;
        else if (healthPercent > 0.3f) healthDisplayImage.sprite = hasArmor ? halfHealthWithArmorImage : halfHealthNoArmorImage;
        else healthDisplayImage.sprite = hasArmor ? quarterHealthWithArmorImage : quarterHealthNoArmorImage;
    }

    private void UpdateStaminaUI()
    {
        if (staminaSlider == null) return;

        staminaSlider.value = currentStamina;
        float staminaPercent = currentStamina / maxStamina;

        if (staminaFillImage != null)
        {
            staminaFillImage.color = staminaPercent > 0.2f ? fullStaminaColor : lowStaminaColor;
        }

        if (staminaSliderImage != null && fullStaminaImage != null && lowStaminaImage != null)
        {
            staminaSliderImage.sprite = staminaPercent > 0.2f ? fullStaminaImage : lowStaminaImage;
        }
    }
}
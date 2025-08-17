using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TopDownShooting : MonoBehaviour
{
    public static TopDownShooting instance;

    [Header("Firing")]
    public Transform firePoint;
    public float projectileSpeed = 10f;
    public GameObject projectilePrefab;
    public int projectilePoolSize = 3;
    private List<GameObject> projectilePool = new List<GameObject>();
    private bool[] projectilePoolActive;
    public GameObject hitParticlePrefab; // Particle pooling (if needed)
    public int particlePoolSize = 3;
    private List<GameObject> particlePool = new List<GameObject>();
    public string[] nonShootingPrefabNames; // Array of prefab names that shouldn't shoot

    [Header("Bullet Ammo")]
    public int maxAmmo = 3;
    private int currentAmmo;
    private const string AmmoSaveKey = "PlayerAmmo"; // Key for saving ammo
    public TextMeshProUGUI ammoText;
    public Texture2D bulletAmmoImage; // Assign the raw image in the Inspector
    public Transform bulletAmmoUIParent; // Assign an empty GameObject in the UI to hold ammo icons
    private List<RawImage> bulletAmmoIcons = new List<RawImage>();
    public Vector2 ammoIconOffset = new Vector2(100f, 0f); // Adjust spacing of ammo icons

    [Header("Molotov")]
    public GameObject molotovPrefab;
    public Transform throwPoint; // An empty GameObject at the player's hand position
    public int maxMolotov = 3;
    private int currentMolotov;
    private const string MolotovSaveKey = "PlayerMolotov"; // Key for saving molotov
    public float throwCooldown = 1f;
    private float nextThrowTime = 0f;
    public Texture2D molotovAmmoImage; // Assign the raw image in the Inspector
    public Transform molotovAmmoUIParent; // Assign an empty GameObject in the UI to hold molotov icons
    private List<RawImage> molotovAmmoIcons = new List<RawImage>();
    public Vector2 molotovIconOffset = new Vector2(100f, 0f); // Adjust spacing of molotov icons
    public TextMeshProUGUI molotovAmmoText; // **NEW: TextMeshProUGUI for Molotov ammo**

    void Awake()
    {
        // Set up the static instance
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Debug.LogError("Multiple TopDownShooting instances found! Ensure only one exists in the scene.");
            Destroy(gameObject);
            return;
        }

        projectilePoolActive = new bool[projectilePoolSize];
        projectilePool = new List<GameObject>(projectilePoolSize);

        for (int i = 0; i < projectilePoolSize; i++)
        {
            GameObject projectile = Instantiate(projectilePrefab); // Don't parent here!
            projectile.SetActive(false);
            projectilePool.Add(projectile);
            projectilePoolActive[i] = false;
        }

        if (hitParticlePrefab != null)
        {
            particlePool = new List<GameObject>(particlePoolSize);
            for (int i = 0; i < particlePoolSize; i++)
            {
                GameObject particle = Instantiate(hitParticlePrefab); // Don't parent here!
                particle.SetActive(false);
                particlePool.Add(particle);
            }
        }

        // Load saved ammo and molotov amounts
        LoadPlayerPrefs();
        InitializeAmmoUI();
        InitializeMolotovUI();
    }

    void Start()
    {
        UpdateAmmoUI();
        UpdateBulletAmmoIcons(); // Initialize visibility based on loaded ammo
        UpdateMolotovUI();
        UpdateMolotovIcons();    // Initialize visibility based on loaded molotovs
    }

    void Update()
    {
        // Check for game pause FIRST
        if (Time.timeScale == 0)
        {
            return; // If paused, exit Update() early
        }
        if (Input.GetKeyDown(KeyCode.F) && currentAmmo > 0)
        {
            if (!IsClickOnNonShootingPrefab()) // Keep the check here
            {
                Shoot();
                RemoveBulletAmmoIcon();
            }
        }

        if (Input.GetKeyDown(KeyCode.G) && Time.time >= nextThrowTime && currentMolotov > 0) // Example: Press 'G' to throw
        {
            nextThrowTime = Time.time + throwCooldown;
            ThrowMolotov();
            RemoveMolotovAmmoIcon();
        }
    }

    void OnDisable()
    {
        // Save ammo and molotov when the script is disabled (e.g., scene change, object destroyed)
        SavePlayerPrefs();
    }

    void LoadPlayerPrefs()
    {
        currentAmmo = PlayerPrefs.GetInt(AmmoSaveKey, maxAmmo); // Load or default to maxAmmo
        currentMolotov = PlayerPrefs.GetInt(MolotovSaveKey, maxMolotov); // Load or default to maxMolotov
    }

    void SavePlayerPrefs()
    {
        PlayerPrefs.SetInt(AmmoSaveKey, currentAmmo);
        PlayerPrefs.SetInt(MolotovSaveKey, currentMolotov);
        PlayerPrefs.Save(); // Ensure data is written to disk
    }

    bool IsClickOnNonShootingPrefab()
    {
        // Check if the mouse click is over a UI element
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return true; // Click is on a UI element, don't shoot
        }

        // If not clicking UI, then check for non-shooting prefab
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit;

        if (Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity))
        {
            hit = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity);
            if (hit.collider != null)
            {
                GameObject clickedObject = hit.collider.gameObject;

                PrefabIdentifier prefabIdentifier = clickedObject.GetComponentInParent<PrefabIdentifier>();
                if (prefabIdentifier != null)
                {
                    foreach (string name in nonShootingPrefabNames)
                    {
                        if (prefabIdentifier.prefabName == name)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false; // No UI element or non-shooting prefab clicked
    }


    void Shoot()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Vector3 direction = (mousePosition - firePoint.position).normalized;

        GameObject projectile = GetPooledObject();

        if (projectile != null)
        {
            int projectileIndex = projectilePool.IndexOf(projectile);
            projectilePoolActive[projectileIndex] = true;

            projectile.SetActive(true);
            projectile.transform.position = firePoint.position; // Position ONLY
            projectile.transform.rotation = firePoint.rotation; // Rotate ONLY

            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = direction * projectileSpeed; // Set velocity directly

                BulletDamage bulletDamage = projectile.GetComponent<BulletDamage>();
                if (bulletDamage != null)
                {
                    bulletDamage.SetHitDirection(direction);
                }
            }
            else
            {
                Debug.LogError("Projectile prefab needs a Rigidbody2D component!");
            }

            currentAmmo--;
            UpdateAmmoUI();
            UpdateBulletAmmoIcons(); // Update UI after shooting
        }
    }

    public GameObject GetPooledObject()
    {
        for (int i = 0; i < projectilePool.Count; i++)
        {
            if (!projectilePoolActive[i])
            {
                return projectilePool[i];
            }
        }
        return null;
    }

    public void ReturnToPool(GameObject obj)
    {
        int projectileIndex = projectilePool.IndexOf(obj);

        if (projectileIndex != -1)
        {
            projectilePoolActive[projectileIndex] = false;
            obj.SetActive(false); // Deactivate FIRST
            obj.transform.position = new Vector3(0, -1000, 0); // Move off-screen
            obj.transform.rotation = Quaternion.identity;     // Reset Rotation
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero; // Reset Velocity
            }
        }
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = "" + currentAmmo;
        }
        else
        {
            Debug.LogError("Ammo TextMeshPro UI element not assigned!");
        }
    }

    public void ReturnToPoolAfterTime(GameObject obj, float time)
    {
        StartCoroutine(ReturnAfterTimeCoroutine(obj, time));
    }

    private System.Collections.IEnumerator ReturnAfterTimeCoroutine(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);
        ReturnToPool(obj);
    }

    void ThrowMolotov()
    {
        if (molotovPrefab != null && throwPoint != null && currentMolotov > 0)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 throwDirection = (mousePosition - (Vector2)throwPoint.position).normalized;
            Debug.Log("Throw Direction: " + throwDirection);

            GameObject molotovInstance = Instantiate(molotovPrefab, throwPoint.position, Quaternion.identity);
            Molotov molotovScript = molotovInstance.GetComponent<Molotov>();
            if (molotovScript != null)
            {
                molotovScript.Throw(throwDirection, throwPoint);
                Debug.Log("Molotov Throw function called.");
                currentMolotov--;
                UpdateMolotovUI(); // Call the updated Molotov UI function
                UpdateMolotovIcons(); // Update UI after throwing
            }
            else
            {
                Debug.LogError("Molotov script not found on instantiated object!");
            }
        }
        else if (currentMolotov <= 0)
        {
            Debug.Log("No molotovs left!");
            // Optionally provide feedback to the player
        }
        else
        {
            Debug.LogError("Molotov Prefab or Throw Point not assigned in the PlayerThrow script!");
        }
    }

    // Public methods to increase ammo and molotov from other scripts
    public void AddAmmo(int amount)
    {
        currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        UpdateAmmoUI();
        UpdateBulletAmmoIcons();
        SavePlayerPrefs(); // Save immediately when ammo is picked up/bought
    }

    public void AddMolotov(int amount)
    {
        currentMolotov = Mathf.Min(currentMolotov + amount, maxMolotov);
        UpdateMolotovUI(); // Call the updated Molotov UI function
        UpdateMolotovIcons();
        SavePlayerPrefs(); // Save immediately when molotov is picked up/bought
    }

    // Public properties to access current ammo and molotov amounts
    public int CurrentAmmo
    {
        get { return currentAmmo; }
        set { currentAmmo = value; UpdateAmmoUI(); UpdateBulletAmmoIcons(); SavePlayerPrefs(); }
    }

    public int CurrentMolotov
    {
        get { return currentMolotov; }
        set { currentMolotov = value; UpdateMolotovUI(); UpdateMolotovIcons(); SavePlayerPrefs(); }
    }

    // Helper function to get mouse position in world space
    Vector2 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = Camera.main.nearClipPlane;
        return Camera.main.ScreenToWorldPoint(mousePos);
    }

    #region UI Handling

    void InitializeAmmoUI()
    {
        if (bulletAmmoUIParent != null && bulletAmmoImage != null)
        {
            for (int i = 0; i < maxAmmo; i++)
            {
                GameObject iconObject = new GameObject("BulletIcon_" + i);
                iconObject.transform.SetParent(bulletAmmoUIParent, false);
                RawImage icon = iconObject.AddComponent<RawImage>();
                icon.texture = bulletAmmoImage;
                bulletAmmoIcons.Add(icon);

                // Position the icons
                RectTransform rectTransform = icon.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = (Vector2.right * i) * 100f;
            }
            // Initial visibility update
            UpdateBulletAmmoIcons();
        }
        else
        {
            Debug.LogError("Bullet Ammo UI Parent or Image not assigned!");
        }
    }

    void UpdateBulletAmmoIcons()
    {
        for (int i = 0; i < bulletAmmoIcons.Count; i++)
        {
            bulletAmmoIcons[i].enabled = i < currentAmmo;
        }
    }

    void RemoveBulletAmmoIcon()
    {
        if (bulletAmmoIcons.Count > 0 && currentAmmo < bulletAmmoIcons.Count)
        {
            bulletAmmoIcons[currentAmmo].enabled = false;
        }
    }

    void InitializeMolotovUI()
    {
        if (molotovAmmoUIParent != null && molotovAmmoImage != null)
        {
            for (int i = 0; i < maxMolotov; i++)
            {
                GameObject iconObject = new GameObject("MolotovIcon_" + i);
                iconObject.transform.SetParent(molotovAmmoUIParent, false);
                RawImage icon = iconObject.AddComponent<RawImage>();
                icon.texture = molotovAmmoImage;
                molotovAmmoIcons.Add(icon);

                // Position the icons
                RectTransform rectTransform = icon.GetComponent<RectTransform>();
                rectTransform.anchoredPosition = (Vector2.right * i) * 100f;
            }
            // Initial visibility update
            UpdateMolotovIcons();
        }
        else
        {
            Debug.LogError("Molotov Ammo UI Parent or Image not assigned!");
        }
    }

    void UpdateMolotovIcons()
    {
        for (int i = 0; i < molotovAmmoIcons.Count; i++)
        {
            molotovAmmoIcons[i].enabled = i < currentMolotov;
        }
    }

    void RemoveMolotovAmmoIcon()
    {
        if (molotovAmmoIcons.Count > 0 && currentMolotov < molotovAmmoIcons.Count)
        {
            molotovAmmoIcons[currentMolotov].enabled = false;
        }
    }

    void UpdateMolotovUI()
    {
        // **Updated: Now updates the molotovAmmoText as well**
        if (molotovAmmoText != null)
        {
            molotovAmmoText.text = "" + currentMolotov;
        }
        else
        {
            Debug.LogError("Molotov TextMeshPro UI element not assigned!");
        }
    }

    #endregion
}
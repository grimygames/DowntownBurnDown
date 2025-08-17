using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class paidRestartButton : MonoBehaviour
{
    [SerializeField] private Button button;
    public int Dpoints = 10;
    public PlayerHealth playerHealth;
    public Canvas deathScreenCanvas;

    // --- NEW: Duration for the invulnerability effect ---
    [Tooltip("How many seconds the player will be invulnerable after restarting.")]
    public float invulnerabilityDuration = 3.0f;

    void Start()
    {
        button.onClick.AddListener(paidRestartGame);
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }
    }

    public void paidRestartGame()
    {
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth reference not set on paidRestartButton!");
            return;
        }

        // Subtract currency
        CollectDiamond.instance.SubtractDiamond(Dpoints);

        // Resume the game
        deathScreenCanvas.gameObject.SetActive(false);
        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }

        // --- RESET PLAYER STATS ---
        playerHealth.currentHealth = playerHealth.maxHealth;
        playerHealth.armorAmount = 0;

        // --- UPDATE UI & TRIGGER EFFECTS ---
        
        // 1. This updates the health display
        playerHealth.UpdateHealthUI();
        
        // 2. This will automatically fade the vignette out because health is now 100%
        playerHealth.UpdateVignette();

        // 3. This starts the invulnerability timer
        playerHealth.ActivateInvulnerability(invulnerabilityDuration);
    }
}
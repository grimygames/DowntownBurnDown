using UnityEngine;

public class CrowdMemberStats : MonoBehaviour
{
		
    [Header("Health Settings")]
    public float maxHealth = 10f;
    private float currentHealth;

    [Header("Damage Settings")]
    public float damageAmount = 1f;

    public float CurrentHealth
    {
        get { return currentHealth; }
        private set { currentHealth = value; }
    }

    private void Start()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            // Handle crowd member death (e.g., destroy the GameObject)
            Destroy(gameObject);
        }
    }
}
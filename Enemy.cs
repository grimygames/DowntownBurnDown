using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 5;
    // Changed currentHealth to a float to handle fractional damage
    public float currentHealth;
    public GameObject CoinSpawn;
    public GameObject DiamondSpawn;
    public float DiamondSpawnChance = 0.5f;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // --- Original method for direct attacks (e.g., player's melee/ranged attacks) ---
    // This now calls the main float method to avoid repeating code.
    public void TakeDamage(int damage, Vector2 hitDirection)
    {
        TakeDamage((float)damage, hitDirection);
    }

    // --- New primary damage method that accepts float values ---
    // This is used for damage over time (like fire) and is now called by the int method.
    public void TakeDamage(float damage, Vector2 hitDirection)
    {
        currentHealth -= damage;
        
        // Apply knockback force if a direction is given
        if (hitDirection != Vector2.zero)
        {
            GetComponent<Rigidbody2D>().AddForce(-hitDirection * 1, ForceMode2D.Impulse);
            StartCoroutine(StopMovementForSeconds(1f));
        }

        // Check if enemy is dead
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator StopMovementForSeconds(float seconds)
    {
        // Wait for the bounce animation
        yield return new WaitForSeconds(seconds);

        // Stop the Rigidbody's movement
        if (GetComponent<Rigidbody2D>() != null)
        {
           GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    void Die()
    {
        // Handle enemy death (e.g., play death animation, drop items, etc.)
        Debug.Log("Enemy died!");
        
        // Spawn loot
        Instantiate(CoinSpawn, transform.position, Quaternion.identity);
        if (Random.value < DiamondSpawnChance)
        {
            float randomX = Random.Range(transform.position.x - .5f, transform.position.x + .5f);
            float randomY = Random.Range(transform.position.y - .5f, transform.position.y + .5f);
            Vector3 randomPosition = new Vector3(randomX, randomY, 0f);
            Instantiate(DiamondSpawn, randomPosition, Quaternion.identity);
        }
        
        // Destroy the enemy object
        Destroy(gameObject);
    }
}
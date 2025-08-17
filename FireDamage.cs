using UnityEngine;
using System.Collections.Generic;

public class FireDamage : MonoBehaviour
{
    [Header("Effects")]
    public float damagePerTick = 25f; // Damage applied each time the effect ticks
    public float timeBetweenTicks = 0.5f; // How often to apply damage and stagger (in seconds)

    [Header("Tags")]
    public string playerTag = "Player";
    public string enemyTag = "Enemy";

    // A dictionary to track the countdown timer for each object in the fire
    private Dictionary<Component, float> damageTimers = new Dictionary<Component, float>();

    private void OnTriggerEnter2D(Collider2D other)
    {
        Component component = null;
        if (other.CompareTag(playerTag))
        {
            component = other.GetComponent<PlayerHealth>();
        }
        else if (other.CompareTag(enemyTag))
        {
            component = other.GetComponent<Enemy>();
        }

        if (component != null && !damageTimers.ContainsKey(component))
        {
            // Add the object to the dictionary and immediately apply the first tick of effects
            damageTimers.Add(component, timeBetweenTicks);
            ApplyEffects(component);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Component component = null;
        if (other.CompareTag(playerTag))
        {
            component = other.GetComponent<PlayerHealth>();
        }
        else if (other.CompareTag(enemyTag))
        {
            component = other.GetComponent<Enemy>();
        }

        if (component != null && damageTimers.ContainsKey(component))
        {
            damageTimers.Remove(component);
        }
    }

    private void Update()
    {
        if (damageTimers.Count == 0) return;

        // Use a temporary list to iterate while allowing modification
        var keys = new List<Component>(damageTimers.Keys);

        foreach (Component key in keys)
        {
            if (key == null)
            {
                damageTimers.Remove(key);
                continue;
            }

            // Countdown the timer for each object
            damageTimers[key] -= Time.deltaTime;

            if (damageTimers[key] <= 0f)
            {
                // Timer is up, apply effects and reset
                ApplyEffects(key);
                damageTimers[key] = timeBetweenTicks;
            }
        }
    }

    private void ApplyEffects(Component target)
    {
        if (target is PlayerHealth player)
        {
            // Apply both damage AND stagger to the player
            player.TakeDamage(damagePerTick, Vector2.zero);
            Vector2 staggerDirection = (player.transform.position - transform.position).normalized;
            player.TriggerStaggerAndFlash(staggerDirection);
        }
        else if (target is Enemy enemy)
        {
            // Just apply damage to enemies
            enemy.TakeDamage(damagePerTick, Vector2.zero);
        }
    }
}
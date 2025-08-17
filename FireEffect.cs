using UnityEngine;

public class FireEffect : MonoBehaviour
{
    public float damagePerSecond = 10f;
    public LayerMask damageableLayers;
    public float damageInterval = 0.2f; // Apply damage every 0.2 seconds

    private float timer = 0f;

    void OnTriggerStay2D(Collider2D other)
    {
        if ((damageableLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                timer += Time.deltaTime;
                if (timer >= damageInterval)
                {
                    // Calculate the damage to apply in this interval
                    float damageThisInterval = damagePerSecond * damageInterval;
                    enemy.TakeDamage((int)damageThisInterval, Vector2.zero);
                    timer -= damageInterval; // Reset the timer by the interval
                }
            }
            // Add more conditions for other damageable object types
        }
    }
}
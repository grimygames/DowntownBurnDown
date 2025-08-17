using UnityEngine;

public class Molotov : MonoBehaviour
{
    public float throwForce = 10f;
    public GameObject firePrefab; // Assign your primary fire effect prefab in the Inspector
    public GameObject secondaryParticlePrefab1; // Assign your second particle effect prefab
    public GameObject secondaryParticlePrefab2; // Assign your third particle effect prefab
    public float explosionRadius = 1f;
    public float fireDuration = 5f;
    public LayerMask damageableLayers; // Layers of objects that can be damaged
    public float timeToExplode = 2f; // Time in seconds before automatic explosion
    public string enemyTag = "Enemy"; // Tag to identify enemy GameObjects
    public float molotovDamageToCrowd = 20; // Damage dealt to crowd members
    public float molotovDamageToEnemy = 20; // Damage dealt to enemies
    public float gangStatusChangeAmount = 10f;

    private Rigidbody2D rb;
    private bool hasExploded = false;
    private float spawnTime;
    private bool triggerEnteredEnemy = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gameObject.SetActive(false); // Initially hide the molotov
    }

    public void Throw(Vector2 direction, Transform playerTransform)
    {
        gameObject.SetActive(true);
        transform.position = playerTransform.position; // Set the spawn point to the player's position
        rb.isKinematic = false;
        rb.linearVelocity = direction.normalized * throwForce; // Use rb.velocity for direct assignment
        hasExploded = false; // Reset the explosion flag for a new throw
        triggerEnteredEnemy = false; // Reset the trigger flag
        spawnTime = Time.time; // Record the time of spawning
        Invoke("TimedExplode", timeToExplode); // Schedule the timed explosion
        Destroy(gameObject, timeToExplode + 0.2f); // Destroy the bottle after the timed explosion
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Basic collision behavior, like stopping movement
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasExploded && other.CompareTag(enemyTag))
        {
            triggerEnteredEnemy = true;
            CancelInvoke("TimedExplode"); // Cancel the timed explosion
            Explode();
        }
    }

    void TimedExplode()
    {
        if (!hasExploded && !triggerEnteredEnemy)
        {
            Explode();
        }
    }

    void Explode()
    {
        if (hasExploded) return; // Prevent multiple explosions

        hasExploded = true;

        // Spawn the primary fire prefab
        if (firePrefab != null)
        {
            GameObject fireInstance = Instantiate(firePrefab, transform.position, Quaternion.identity);
            Destroy(fireInstance, fireDuration);
        }
        else
        {
            Debug.LogError("Fire Prefab is not assigned to the Molotov script!");
        }

        // Spawn the second particle system
        if (secondaryParticlePrefab1 != null)
        {
            GameObject secondaryInstance1 = Instantiate(secondaryParticlePrefab1, transform.position, Quaternion.identity);
            Destroy(secondaryInstance1, fireDuration); // You can adjust the duration for secondary particles
        }
        else
        {
            Debug.LogWarning("Secondary Particle Prefab 1 is not assigned to the Molotov script!");
        }

        // Spawn the third particle system
        if (secondaryParticlePrefab2 != null)
        {
            GameObject secondaryInstance2 = Instantiate(secondaryParticlePrefab2, transform.position, Quaternion.identity);
            Destroy(secondaryInstance2, fireDuration); // You can adjust the duration for secondary particles
        }
        else
        {
            Debug.LogWarning("Secondary Particle Prefab 2 is not assigned to the Molotov script!");
        }

        // Apply damage to nearby objects
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius, damageableLayers);
        foreach (Collider2D hitCollider in hitColliders)
        {
            CrowdMemberStats crowdMember = hitCollider.GetComponent<CrowdMemberStats>();
            Enemy enemy = hitCollider.GetComponent<Enemy>();

            if (crowdMember != null)
            {
                // We found a CrowdMemberStats component!
                Debug.Log("Hit a crowd member with health: " + crowdMember.CurrentHealth);

                // Apply damage to the crowd member
                crowdMember.TakeDamage(20);

            }
            else if (enemy != null)
            {
                // Calculate the direction from the explosion center to the enemy

                Vector2 hitDirection = (hitCollider.transform.position - transform.position).normalized;
                enemy.TakeDamage(20, hitDirection);

            }
            else if (hitCollider.CompareTag("gang1"))
            {
                // Find the GangStatusController. You might want to cache this reference in Start() for efficiency.
                GangStatusController gangStatusController = FindObjectOfType<GangStatusController>();
                if (gangStatusController != null)
                {
                    gangStatusController.ChangeGangStatus(-gangStatusChangeAmount);
                }
                else
                {
                    Debug.LogError("GangStatusController not found in the scene!");
                }
            }
            else if (hitCollider.CompareTag("gang2"))
            {
                // Find the GangStatusController. You might want to cache this reference in Start() for efficiency.
                GangStatusController gangStatusController = FindObjectOfType<GangStatusController>();
                if (gangStatusController != null)
                {
                    gangStatusController.ChangeGangStatus(gangStatusChangeAmount);
                }
                else
                {
                    Debug.LogError("GangStatusController not found in the scene!");
                }
            }
            // You can add more conditions for other damageable object types
        }

        // Destroy the molotov object itself after exploding
        Destroy(gameObject);
    }

    // For debugging purposes, you can draw the explosion radius in the editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
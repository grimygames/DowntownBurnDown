using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BulletDamage : MonoBehaviour
{
    public int damage = 1;
    private Vector2 hitDirection;
    private TopDownShooting topDownShootingScript;
    public GameObject hitParticlePrefab;
    public int particlePoolSize = 20;
    private List<GameObject> particlePool = new List<GameObject>();
    private bool[] particlePoolActive;
    public float bulletLifetime = 2f; // Lifetime of the bullet in seconds
	
	private Coroutine lifetimeCoroutine;

    void Awake()
    {
        particlePoolActive = new bool[particlePoolSize];
        particlePool = new List<GameObject>(particlePoolSize);

        for (int i = 0; i < particlePoolSize; i++)
        {
            GameObject particle = Instantiate(hitParticlePrefab, transform);
            particle.SetActive(false);
            particlePool.Add(particle);
            particlePoolActive[i] = false;
        }
    }

    void Start()
    {
        topDownShootingScript = GameObject.FindGameObjectWithTag("Player").GetComponent<TopDownShooting>();
        if (topDownShootingScript == null)
        {
            Debug.LogError("TopDownShooting script not found!");
        }

        // Start the bullet's lifetime timer
        StartCoroutine(BulletLifeTimer());
    }

    // This is called by the TopDownShooting script when the bullet is *activated* from the pool
    public void Initialize(Vector2 direction)
    {
         hitDirection = direction;

        // Check if a coroutine is already running (important!)
        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine); // Stop any existing coroutine
        }

        lifetimeCoroutine = StartCoroutine(BulletLifeTimer()); // Start a *new* coroutine
    }
	
    public void SetHitDirection(Vector2 direction)
    {
        hitDirection = direction;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.collider);
    }

    private void HandleCollision(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            ReturnToPool();
            SpawnParticle(transform.position);
            return;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage, hitDirection);
            ReturnToPool();
            SpawnParticle(transform.position);
        }
    }

    void ReturnToPool()
    {
      if (topDownShootingScript != null)
        {
            // Stop the coroutine *before* returning to the pool
            if (lifetimeCoroutine != null) 
            {
                StopCoroutine(lifetimeCoroutine);
                lifetimeCoroutine = null; // Important: Clear the reference!
            }

            topDownShootingScript.ReturnToPool(gameObject);
        }
        else
        {
            Debug.LogError("TopDownShooting script not found!");
        }
    }

    private IEnumerator BulletLifeTimer()
    {
        yield return new WaitForSeconds(bulletLifetime);
        ReturnToPool();
    }

    private void SpawnParticle(Vector3 position)
    {
        GameObject particle = GetPooledParticle();

        if (particle != null)
        {
            int particleIndex = particlePool.IndexOf(particle);
            particlePoolActive[particleIndex] = true;

            particle.transform.position = position;
            particle.SetActive(true);

            StartCoroutine(ReturnParticleToPool(particle, 1f));
        }
    }

    private GameObject GetPooledParticle()
    {
        for (int i = 0; i < particlePool.Count; i++)
        {
            if (!particlePoolActive[i])
            {
                return particlePool[i];
            }
        }
        return null;
    }

    private IEnumerator ReturnParticleToPool(GameObject particle, float delay)
    {
        yield return new WaitForSeconds(delay);
        int particleIndex = particlePool.IndexOf(particle);
        if (particleIndex != -1)
        {
            particlePoolActive[particleIndex] = false;
            particle.SetActive(false);
        }
    }
}
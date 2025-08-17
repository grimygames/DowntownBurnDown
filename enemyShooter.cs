using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class enemyShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float minFireRate = 1f;
    public float maxFireRate = 3f;
    public int poolSize = 20;
    public float detectionRange = 10f;

    private List<GameObject> bulletPool;
    private float nextFireTime;
    private Camera mainCamera; // Reference to the main camera
    private Renderer enemyRenderer; // Reference to the enemy's renderer

    void Start()
    {
        bulletPool = new List<GameObject>();
        for (int i = 0; i < poolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);
            bulletPool.Add(bullet);
        }

        nextFireTime = Time.time + Random.Range(minFireRate, maxFireRate);
        mainCamera = Camera.main; // Get the main camera
        enemyRenderer = GetComponent<Renderer>(); // Get the enemy's renderer
		
    }

    void Update()
    {
        if (enemyRenderer != null && mainCamera != null && enemyRenderer.isVisible) // Check if visible
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

                if (distanceToPlayer <= detectionRange)
                {
                    if (Time.time > nextFireTime)
                    {
                        Shoot();
                        nextFireTime = Time.time + Random.Range(minFireRate, maxFireRate);
                    }
                }
            }
        }
    }

    void Shoot()
    {
        for (int i = 0; i < bulletPool.Count; i++)
        {
            if (!bulletPool[i].activeInHierarchy)
            {
                GameObject bullet = bulletPool[i];
                bullet.transform.position = firePoint.position;
                bullet.transform.rotation = firePoint.rotation;

                enemyBullet bulletScript = bullet.GetComponent<enemyBullet>();
                if (bulletScript != null)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    Vector2 direction = Vector2.zero;

                    if (player != null)
                    {
                        direction = (player.transform.position - firePoint.position).normalized;
                        bulletScript.SetDirection(direction);
                    }
                    else
                    {
                        Debug.LogError("Player not found! Make sure the player has the tag 'Player'.");
                    }

                    bullet.SetActive(true);

                    Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        rb.AddForce(direction * bulletScript.speed, ForceMode2D.Impulse);
                    }
                }
                return;
            }
        }
        Debug.LogWarning("Bullet pool is empty! Consider increasing the pool size.");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
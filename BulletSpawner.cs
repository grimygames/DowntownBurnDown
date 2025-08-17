using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
   public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fireRate = 1f;

    private Vector2 currentDirection = Vector2.up;
    private Coroutine fireCoroutine;

    public float shootingRange = 3f;
    public float bulletSpeed = 10f;
    public float bulletLifetime = 3f;

    private bool isEnemyInRange = false;

    void Start()
    {
       // StopFiring();
    }

    void Update()
    {
        // Update current direction based on player input
        // ...

        // Check if an enemy is within range
        GameObject closestEnemy = FindClosestEnemyWithinRange();
        isEnemyInRange = closestEnemy != null;

        // Start or stop firing based on enemy range
        if (isEnemyInRange && fireCoroutine == null)
        {
            StartFiring();
        }
        else if (!isEnemyInRange && fireCoroutine != null)
        {
            StopFiring();
        }
    }

    void StartFiring()
    {
        fireCoroutine = StartCoroutine(FireContinuously());
    }

    void StopFiring()
    {
        StopCoroutine(fireCoroutine);
        fireCoroutine = null;
    }

    IEnumerator FireContinuously()
    {
        while (true)
        {
            Vector3 direction = FindClosestEnemyWithinRange().transform.position - transform.position;
            direction.Normalize();

            GameObject bullet = Instantiate(bulletPrefab, spawnPoint.position, Quaternion.identity);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;

            // Destroy the bullet after its lifetime
            Destroy(bullet, bulletLifetime);

            yield return new WaitForSeconds(fireRate);
        }
    }

    GameObject FindClosestEnemyWithinRange()
    {
        GameObject closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");   


        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance   
 && distance <= shootingRange)
            {
                closestEnemy = enemy;
                closestDistance = distance;
            }
        }

        return closestEnemy;
    }
	
}

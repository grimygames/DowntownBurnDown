using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    
    public int damage = 1;
    public float lifetime = 3f;
	 public float speed = 3f;
	 public float range = 3f;


    private Rigidbody2D rb;
    private float startTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
      // rb.AddForce(transform.position * speed, ForceMode2D.Impulse);
        startTime = Time.time;

    }

    void Update()
    {
        if (Time.time - startTime >= lifetime)
        {
            Destroy(gameObject);
        }
		// Find the nearest enemy and adjust velocity
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy != null && Vector3.Distance(transform.position, nearestEnemy.transform.position) <= range)   

        {
            // Calculate the direction to the nearest enemy
            Vector3 direction = nearestEnemy.transform.position - transform.position;
            direction.Normalize();

            // Set the bullet's velocity towards the nearest enemy
            rb.linearVelocity = direction * speed;
        }
        else
        {
            // No enemy within range, stop shooting
            rb.linearVelocity = Vector2.zero;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                Vector3 direction = transform.position - enemy.transform.position;
                direction.Normalize();
                enemy.TakeDamage(damage, direction); 

            }

            Destroy(gameObject);   

        }
    }
	GameObject FindNearestEnemy()
    {
        GameObject nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestEnemy = enemy;
                nearestDistance = distance;
            }
        }

        return nearestEnemy;   

    }
}
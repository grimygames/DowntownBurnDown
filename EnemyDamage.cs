using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
public float damageAmount = 10f;
public PlayerHealth playerHealth; // Reference to the player's health script

void Start()
{
    playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>();
}

void OnTriggerEnter2D(Collider2D other)   

{
    if (other.tag == "Player")   

    {
        var player = GameObject.FindGameObjectWithTag("Player");
      Vector3 direction = transform.position - player.transform.position;
      direction.Normalize();
	   playerHealth.TakeDamage(damageAmount, direction);
    }
}
}

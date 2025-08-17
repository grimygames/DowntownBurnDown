using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharge : MonoBehaviour
{
    public float chargeSpeed = 5f;
    public float chargeRange = 10f;
    public float stopDistance = 2f;

    private Transform player;
    private bool isCharging = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (!isCharging && Vector2.Distance(transform.position, player.position) <= chargeRange)
        {
            isCharging = true;
            StartCoroutine(Charge());
        }
    }

    IEnumerator Charge()
    {
        while (isCharging)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            transform.Translate(direction * chargeSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, player.position) <= stopDistance)
            {
                isCharging = false;
                break;
            }

            yield return null;
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject item1;
    public GameObject item2;
    public GameObject item3;   


    public float item1SpawnChance = 30f;
    public float item2SpawnChance = 50f;
    public float item3SpawnChance = 20f;

    private void OnDestroy()
    {
        float randomChance = Random.Range(0f, 100f);

        if (randomChance <= item1SpawnChance)
        {
            Instantiate(item1, transform.position, transform.rotation);
        }
        else if (randomChance <= item1SpawnChance + item2SpawnChance)
        {
            Instantiate(item2, transform.position, transform.rotation);
        }
        else
        {
            Instantiate(item3, transform.position, transform.rotation);
        }
    }
}
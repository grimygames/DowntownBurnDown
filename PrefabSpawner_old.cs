using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawner_old : MonoBehaviour
{
    public GameObject[] prefabToSpawn;
    public int numberOfPrefabs = 10;
    public Vector2 spawnArea;

    private Dictionary<GameObject, int> prefabCounts = new Dictionary<GameObject, int>();

    void Start()
    {
        // Create a prefab pool for each type of prefab
        foreach (GameObject prefab in prefabToSpawn)
        {
            prefabCounts[prefab] = 0;
            GameObject prefabPool = new GameObject(prefab.name + " Pool");

            for (int i = 0; i < numberOfPrefabs; i++)
            {
                GameObject instance = Instantiate(prefab, prefabPool.transform);
                instance.SetActive(false);
                prefabCounts[prefab]++;
            }
        }

        // Spawn prefabs from the pools, ensuring they don't overlap
        for (int i = 0; i < numberOfPrefabs; i++)
        {
            GameObject prefab = GetRandomPrefab();
            if (prefab != null)
            {
                Vector3 randomPosition = GetRandomPosition(prefab);
                prefab.SetActive(true);
                prefab.transform.position = randomPosition;
            }
        }
    }

GameObject GetRandomPrefab()
{
    int totalPrefabs = 0;
    foreach (KeyValuePair<GameObject, int> kvp in prefabCounts)
    {
        totalPrefabs += kvp.Value;
    }

    int randomIndex = Random.Range(0, totalPrefabs);
    int currentCount = 0;

    foreach (KeyValuePair<GameObject, int> kvp in prefabCounts)
    {
        currentCount += kvp.Value;
        if (randomIndex < currentCount)
        {
            // Create a copy of the KeyValuePair
            KeyValuePair<GameObject, int> newKvp = new KeyValuePair<GameObject, int>(kvp.Key, kvp.Value - 1);

            // Update the dictionary with the modified copy
            prefabCounts[newKvp.Key] = newKvp.Value;

            return newKvp.Key;
        }
    }

    return null;
}

    Vector3 GetRandomPosition(GameObject prefab)
    {
        Vector3 randomPosition = new Vector3(Random.Range(-spawnArea.x / 2, spawnArea.x / 2), Random.Range(-spawnArea.y / 2, spawnArea.y / 2), 0);

        // Check for overlap with existing prefabs
        Collider2D[] colliders = Physics2D.OverlapCircleAll(randomPosition, prefab.GetComponent<Collider2D>().bounds.extents.magnitude);
        if (colliders.Length > 0)
        {
            // Retry with a new random position
            return GetRandomPosition(prefab);
        }

        return randomPosition;
    }
}
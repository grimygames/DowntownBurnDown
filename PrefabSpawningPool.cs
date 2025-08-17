using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawningPool : MonoBehaviour
{
    public GameObject[] treePrefabs;
    public GameObject[] objectPrefabs;
    public Vector2 spawnAreaSize;
    public float minimumDistanceBetweenTrees = 10f;
    public float minimumDistanceBetweenObjects = 10f;

    private List<Vector2> occupiedTreePositions = new List<Vector2>();
    private List<Vector2> occupiedObjectPositions = new List<Vector2>();

    void OnEnable()
    {
        PopulateTreesAndObjects();
    }

    void PopulateTreesAndObjects()
    {
        // Clear occupied positions to ensure respawning
        occupiedTreePositions.Clear();
        occupiedObjectPositions.Clear();

        // Populate trees
        for (int i = 0; i < treePrefabs.Length; i++)
        {
            GameObject treePrefab = treePrefabs[i];
            int treeCount = (int)(spawnAreaSize.x * spawnAreaSize.y / (minimumDistanceBetweenTrees * minimumDistanceBetweenTrees));

            for (int j = 0; j < treeCount; j++)
            {
                Vector2 randomPosition = GetRandomValidPosition(occupiedTreePositions, minimumDistanceBetweenTrees);

                if (randomPosition != Vector2.zero)
                {
                    Instantiate(treePrefab, randomPosition, Quaternion.identity);
                    occupiedTreePositions.Add(randomPosition);
                }
            }
        }

        // Populate objects
        for (int i = 0; i < objectPrefabs.Length; i++)
        {
            GameObject objectPrefab = objectPrefabs[i];
            int objectCount = (int)(spawnAreaSize.x * spawnAreaSize.y / (minimumDistanceBetweenObjects * minimumDistanceBetweenObjects));

            for (int j = 0; j < objectCount; j++)
            {
                Vector2 randomPosition = GetRandomValidPosition(occupiedObjectPositions, minimumDistanceBetweenObjects);

                if (randomPosition != Vector2.zero)
                {
                    Instantiate(objectPrefab, randomPosition, Quaternion.identity);
                    occupiedObjectPositions.Add(randomPosition);
                }
            }
        }
    }

    Vector2 GetRandomValidPosition(List<Vector2> occupiedPositions, float minimumDistance)
    {
        Vector2 spawnCenter = transform.position;

        for (int i = 0; i < 100; i++) // Try 100 times to find a valid position
        {
            Vector2 randomPosition = spawnCenter + new Vector2(Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2), Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2));

            bool isValid = true;
            foreach (Vector2 occupiedPosition in occupiedPositions)
            {
                if (Vector2.Distance(randomPosition, occupiedPosition) < minimumDistance)
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                return randomPosition;
            }
        }

        return Vector2.zero; // No valid position found
    }
}

using UnityEngine;
using UnityEngine.UI;

public class CrowdManager : MonoBehaviour
{
    [Header("Crowd Settings")]
    public GameObject[] crowdPrefabs; // Array of different crowd member prefabs
    public int crowdSize = 100;
    public Vector2 spawnAreaCenter = Vector2.zero;
    public Vector2 spawnAreaSize = new Vector2(10f, 10f);

    private void Start()
    {
        SpawnCrowd();
    }

    private void SpawnCrowd()
    {
        if (crowdPrefabs == null || crowdPrefabs.Length == 0)
        {
            Debug.LogError("Crowd Prefabs array is empty or not assigned!");
            return;
        }

        for (int i = 0; i < crowdSize; i++)
        {
            // Calculate a random position within the spawn area
            float randomX = Random.Range(spawnAreaCenter.x - spawnAreaSize.x / 2f, spawnAreaCenter.x + spawnAreaSize.x / 2f);
            float randomY = Random.Range(spawnAreaCenter.y - spawnAreaSize.y / 2f, spawnAreaCenter.y + spawnAreaSize.y / 2f);
            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

            // Randomly select a prefab from the array
            GameObject randomPrefab = crowdPrefabs[Random.Range(0, crowdPrefabs.Length)];

            // Instantiate the prefab
            Instantiate(randomPrefab, spawnPosition, Quaternion.identity);
        }
    }
}


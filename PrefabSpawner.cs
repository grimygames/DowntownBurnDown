using UnityEngine;
using System.Collections.Generic; // For List

public class PrefabSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public List<string> pooledPrefabTags; // Tags of prefabs to spawn from ObjectPooler
    public float spawnRadius = 5f;

    [Header("Player Proximity")]
    public string playerTag = "Player"; // Tag of your player GameObject
    public float detectionRadius = 10f;
    
    private Transform _playerTransform;
    private bool _hasSpawned = false; // New flag to track if we've spawned

    void Start()
    {
        // Find the player object by tag
        GameObject playerObj = GameObject.FindWithTag(playerTag);
        if (playerObj != null)
        {
            _playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("Player with tag '" + playerTag + "' not found! Spawner will not function correctly.");
        }
    }

    void Update()
    {
        if (_playerTransform == null || _hasSpawned) return; // If already spawned or no player, do nothing

        // Check player proximity
        float distanceToPlayer = Vector3.Distance(transform.position, _playerTransform.position);
        
        // If player is in range and we haven't spawned yet
        if (distanceToPlayer <= detectionRadius && !_hasSpawned)
        {
            SpawnRandomPrefab();
            _hasSpawned = true; // Set the flag to true after spawning
        }
    }

    void SpawnRandomPrefab()
    {
        if (pooledPrefabTags.Count == 0)
        {
            Debug.LogWarning("No prefab tags assigned to spawner: " + gameObject.name);
            return;
        }

        // Choose a random prefab tag from the list
        string tagToSpawn = pooledPrefabTags[Random.Range(0, pooledPrefabTags.Count)];


        Vector3 spawnPosition = transform.position;
        
        // Ensure the object has the PooledPrefab script and IPooledObject interface if needed
        ObjectPooler.Instance.SpawnFromPool(tagToSpawn, spawnPosition, Quaternion.identity);
    }

    // Optional: Draw detection and spawn radius in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
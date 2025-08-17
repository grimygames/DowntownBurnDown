using UnityEngine;
using System.Collections.Generic; 

public class SpawnPoint : MonoBehaviour
{
    [Tooltip("Drag and drop the prefabs you want to spawn into this array.")]
    public GameObject[] prefabsToSpawn;

    [Tooltip("If true, a random prefab will be spawned when the game starts.")]
    public bool spawnOnStart = true;

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnRandomPrefab();
        }
    }

    public void SpawnRandomPrefab()
    {
        // Check if the array of prefabs is assigned and not empty
        if (prefabsToSpawn == null || prefabsToSpawn.Length == 0)
        {
            Debug.LogWarning("SpawnPoint: No prefabs assigned to 'prefabsToSpawn' array on GameObject " + gameObject.name + ".");
            return; // Exit if no prefabs are set
        }

        // Generate a random index within the bounds of the array
        int randomIndex = Random.Range(0, prefabsToSpawn.Length);

        // Get the chosen prefab from the array
        GameObject prefabToInstantiate = prefabsToSpawn[randomIndex];


        if (prefabToInstantiate != null)
        {

            Instantiate(prefabToInstantiate, transform.position, transform.rotation);
            Debug.Log("Spawned: " + prefabToInstantiate.name + " at " + transform.position);
        }
        else
        {
            Debug.LogWarning("SpawnPoint: The prefab at index " + randomIndex + " in 'prefabsToSpawn' array is null on GameObject " + gameObject.name + ".");
        }
    }
}

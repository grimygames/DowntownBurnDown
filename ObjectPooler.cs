using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;

    [System.Serializable]
    public class Pool
    {
        public string tag; // Unique identifier for this pool
        public GameObject prefab;
        public int size; // Initial size of the pool
    }

    public List<Pool> pools;
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }
            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    // Call this when a level is closed or you want to clear all active pooled objects
    public void DespawnAllPooledObjects()
    {
        foreach (var poolEntry in poolDictionary)
        {
            // Get a temporary list of all active objects in this pool
            List<GameObject> activeObjects = new List<GameObject>();
            foreach (GameObject obj in poolEntry.Value)
            {
                if (obj.activeSelf)
                {
                    activeObjects.Add(obj);
                }
            }

            // Deactivate and re-enqueue active objects
            foreach (GameObject obj in activeObjects)
            {
                obj.SetActive(false);
                poolEntry.Value.Enqueue(obj); // Re-enqueue for future use
            }
        }
        Debug.Log("All pooled objects despawned.");
    }


    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool with tag " + tag + " doesn't exist.");
            return null;
        }

        GameObject objectToSpawn = poolDictionary[tag].Dequeue();

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        // Optionally, call an interface or component on the spawned object
        // if it needs to reset or initialize itself for reuse.
        IPooledObject pooledObj = objectToSpawn.GetComponent<IPooledObject>();
        if (pooledObj != null)
        {
            pooledObj.OnObjectSpawn();
        }

        // Re-enqueue the object at the end of the queue
        poolDictionary[tag].Enqueue(objectToSpawn);

        return objectToSpawn;
    }
}

public interface IPooledObject
{
    void OnObjectSpawn();
}
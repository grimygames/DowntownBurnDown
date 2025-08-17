using UnityEngine;

public class PooledPrefab : MonoBehaviour, IPooledObject
{

    private float _currentLifetime;

    void OnEnable()
    {

    }

    void Update()
    {

    }

    public void OnObjectSpawn()
    {
        // This method is called by the ObjectPooler when the object is spawned.
        // Use this to reset its state (e.g., health, position, particles).
        Debug.Log(gameObject.name + " spawned from pool!");
        // Example: Resetting health
        // myHealthComponent.ResetHealth();
    }

    public void ReturnToPool()
    {
        // Call this when the object needs to be deactivated and returned to the pool
        gameObject.SetActive(false);
        // No need to manually re-enqueue, ObjectPooler does that immediately after dequeueing
    }
}
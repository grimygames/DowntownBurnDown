using UnityEngine;

public class ParticleCollisionToggle : MonoBehaviour
{
    private ParticleSystem ps;

    void Start()
    {
        // Get the ParticleSystem component from the GameObject
        ps = GetComponent<ParticleSystem>();

        // Get the CollisionModule
        var collisionModule = ps.collision;

        // Disable the CollisionModule
        collisionModule.enabled = false;
    }
}
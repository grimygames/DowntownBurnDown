using UnityEngine;
using System.Collections.Generic; // Required for List

/// <summary>
/// This script enables a particle effect on an object when it is touched by
/// specific "fire" particles, allowing fire to "spread".
/// Attach this script to the GameObjects you want to be flammable.
/// </summary>
public class FireSpread : MonoBehaviour
{
    [Tooltip("The tag of the Particle System that represents 'fire' particles. " +
             "Ensure your fire particle system's GameObject has this tag.")]
    public string fireParticleTag = "FireParticle";

    [Tooltip("List of tags that this GameObject must have to be considered flammable. " +
             "If this list is empty, any object with this script will be flammable.")]
    public List<string> flammableTags = new List<string> { "Flammable" };

    [Tooltip("The Particle System to enable and play when fire spreads to this object. " +
             "Drag a Particle System component from this GameObject or a child here.")]
    public ParticleSystem spreadFireEffect;

    // A flag to prevent the effect from playing repeatedly if already active
    private bool isBurning = false;

    /// <summary>
    /// Called when a Particle System collides with this GameObject.
    /// The 'other' parameter is the GameObject of the Particle System that caused the collision.
    /// </summary>
    /// <param name="other">The GameObject of the Particle System that collided with this object.</param>
    void OnParticleCollision(GameObject other)
    {
        // 1. Check if the colliding particle system is our designated "fire"
        if (other.CompareTag(fireParticleTag))
        {
            // 2. Check if this object is configured as flammable (has a matching tag)
            bool isThisObjectFlammable = false;
            if (flammableTags.Count == 0)
            {
                // If no specific flammable tags are defined, assume any object with this script is flammable.
                isThisObjectFlammable = true;
            }
            else
            {
                // Check if this GameObject's tag matches any in the flammableTags list
                foreach (string tag in flammableTags)
                {
                    if (gameObject.CompareTag(tag))
                    {
                        isThisObjectFlammable = true;
                        break; // Found a matching tag, no need to check further
                    }
                }
            }

            // 3. If it's fire and this object is flammable, and it's not already burning
            if (isThisObjectFlammable && !isBurning)
            {
                // 4. Try to enable and play the spread fire effect
                if (spreadFireEffect != null)
                {
                    spreadFireEffect.Play();
                    isBurning = true; // Set flag to indicate it's now burning
                    Debug.Log($"{gameObject.name} caught fire from {other.name}!");

                    // Optional: You might want to disable this script or destroy the object after a delay
                    // For example, to make the fire eventually die out or the object be destroyed:
                    // Destroy(gameObject, spreadFireEffect.main.duration); // Destroy after particle duration
                }
                else
                {
                    Debug.LogWarning($"Spread Fire Effect not assigned on {gameObject.name}. " +
                                     "Fire cannot spread without a Particle System assigned to 'spreadFireEffect'.");
                }
            }
        }
    }

    /// <summary>
    /// Optional: A method to manually extinguish the fire.
    /// You might call this from another script (e.g., a water hose script).
    /// </summary>
    public void Extinguish()
    {
        if (isBurning && spreadFireEffect != null)
        {
            spreadFireEffect.Stop();
            isBurning = false;
            Debug.Log($"{gameObject.name} has been extinguished.");
        }
    }
}

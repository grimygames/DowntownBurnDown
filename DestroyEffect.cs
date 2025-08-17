using UnityEngine;

public class DestroyEffect : MonoBehaviour
{
    // Static flag to check if the application is quitting.
    // This is a workaround for older Unity versions that don't have Application.isQuitting.
    private static bool applicationIsQuitting = false;

    // Public variables to be set in the Unity Inspector
    [Header("Sound Effects")]
    [Tooltip("An array of audio clips to choose from when this GameObject is destroyed. One will be played randomly.")]
    public AudioClip[] destroySounds; // Changed to an array

    [Tooltip("The volume at which the destroy sound will play.")]
    [Range(0f, 1f)]
    public float soundVolume = 1.0f;

    [Header("Particle Effects")]
    [Tooltip("The particle system to play when this GameObject is destroyed.")]
    public GameObject destroyParticlesPrefab; // Use GameObject to allow instantiating a prefab

    [Tooltip("The duration in seconds after which the instantiated particle system will be destroyed.")]
    public float particleDestroyDelay = 3.0f;

    /// <summary>
    /// Called when the application is quitting.
    /// We set a static flag here to indicate that the application is shutting down.
    /// This prevents OnDestroy from trying to create new objects during cleanup.
    /// </summary>
    void OnApplicationQuit()
    {
        applicationIsQuitting = true;
    }

    /// <summary>
    /// Called when the MonoBehaviour will be destroyed.
    /// This is where we'll play our sound and particle effects.
    /// </summary>
    void OnDestroy()
    {
        // Check if the application is quitting using our custom flag.
        // This is important because OnDestroy can be called when the application is closing,
        // and trying to play sounds or instantiate objects then can cause errors or warnings.
        if (applicationIsQuitting)
        {
            return;
        }

        // --- Play Sound Effect ---
        // Check if there are any destroy sounds in the array
        if (destroySounds != null && destroySounds.Length > 0)
        {
            // Select a random audio clip from the array
            AudioClip selectedSound = destroySounds[Random.Range(0, destroySounds.Length)];

            if (selectedSound != null)
            {
                // Create a new GameObject to play the sound.
                // This ensures the sound continues to play even after the original GameObject is destroyed.
                GameObject soundGameObject = new GameObject("DestroySoundEffect");
                AudioSource audioSource = soundGameObject.AddComponent<AudioSource>();

                // Configure the AudioSource
                audioSource.clip = selectedSound; // Use the randomly selected sound
                audioSource.volume = soundVolume;
                audioSource.spatialBlend = 1.0f; // Make it a 3D sound
                audioSource.transform.position = transform.position; // Play sound at the destroyed object's position

                // Play the sound
                audioSource.Play();

                // Destroy the temporary sound GameObject after the sound has finished playing
                Destroy(soundGameObject, selectedSound.length);
            }
            else
            {
                Debug.LogWarning("DestroyEffect: A null AudioClip was found in the destroySounds array. Please ensure all array elements are assigned.", this);
            }
        }

        // --- Play Particle Effect ---
        if (destroyParticlesPrefab != null)
        {
            // Instantiate the particle system prefab at the position of the destroyed GameObject.
            // Ensure the prefab itself has a ParticleSystem component attached.
            GameObject particlesInstance = Instantiate(destroyParticlesPrefab, transform.position, Quaternion.identity);

            // Get the ParticleSystem component from the instantiated object.
            ParticleSystem ps = particlesInstance.GetComponent<ParticleSystem>();

            if (ps != null)
            {
                // Play the particle system if it's not already playing (though Instantiate usually plays it).
                if (!ps.isPlaying)
                {
                    ps.Play();
                }

                // Destroy the particle system instance after a delay, or after its duration if it's a one-shot.
                // If particleDestroyDelay is set, use that. Otherwise, try to get the duration from the particle system.
                float actualDestroyDelay = particleDestroyDelay > 0 ? particleDestroyDelay : ps.main.duration + ps.main.startLifetime.constantMax;
                Destroy(particlesInstance, actualDestroyDelay);
            }
            else
            {
                Debug.LogWarning("DestroyEffect: The assigned destroyParticlesPrefab does not have a ParticleSystem component.", this);
                // If no particle system, just destroy the instantiated GameObject after a short delay
                Destroy(particlesInstance, particleDestroyDelay > 0 ? particleDestroyDelay : 2.0f);
            }
        }
    }
}
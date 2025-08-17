using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management events if needed for DontDestroyOnLoad scenarios

/// <summary>
/// Manages the instantiation and toggling of a specific prefab.
/// Ensures that only one instance of the assigned prefab (identified by its tag)
/// exists in the scene at any given time, destroying any duplicates found.
/// </summary>
public class TogglePrefabOnButtonPress : MonoBehaviour
{
    [Tooltip("Assign the prefab you want to instantiate and toggle.")]
    public GameObject prefabToToggle; // Assign your prefab in the Inspector

    [Tooltip("The unique tag assigned to your prefab. This is used to find and manage duplicates.")]
    public string prefabTag = "ManagedPrefab"; // IMPORTANT: Assign this tag to your prefab in Unity!

    private bool isPrefabActive = false;
    private GameObject instantiatedPrefab; // Reference to the currently managed instance

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Used here to clean up any existing duplicate instances of the prefab
    /// that might have persisted from previous scenes (e.g., if the prefab itself
    /// has DontDestroyOnLoad) or were manually placed.
    /// </summary>
    void Awake()
    {
        // Warn the user if the prefab doesn't have the specified tag, as it's crucial for duplicate management.
        if (prefabToToggle != null && !prefabToToggle.CompareTag(prefabTag))
        {
            Debug.LogWarning($"Prefab '{prefabToToggle.name}' does not have the tag '{prefabTag}'. " +
                             "Please add this tag to the prefab in the Unity Editor for proper duplicate management. " +
                             "Go to your prefab asset, select 'Add Tag...' in the Inspector, create '{prefabTag}', then assign it to the prefab.");
        }

        // Perform an initial cleanup to ensure no duplicates exist when this script starts.
        CleanUpExistingInstances();
    }

    /// <summary>
    /// Finds all GameObjects in the scene with the specified 'prefabTag'.
    /// If multiple are found, it destroys all but one.
    /// If a 'instantiatedPrefab' reference is already held by this script, it attempts to keep that one.
    /// Otherwise, it keeps the first one found.
    /// </summary>
    private void CleanUpExistingInstances()
    {
        // Find all objects currently in the scene with the specified tag.
        GameObject[] existingPrefabs = GameObject.FindGameObjectsWithTag(prefabTag);

        // If there are any objects found with the tag...
        if (existingPrefabs.Length > 0)
        {
            // Determine which object to keep.
            // Prioritize the one already managed by this script, if any.
            // Otherwise, keep the first one found in the array.
            GameObject objectToKeep = instantiatedPrefab;
            if (objectToKeep == null)
            {
                objectToKeep = existingPrefabs[0];
            }

            // Iterate through all found prefabs and destroy any that are not the one we decided to keep.
            for (int i = 0; i < existingPrefabs.Length; i++)
            {
                if (existingPrefabs[i] != objectToKeep)
                {
                    Debug.Log($"Destroying duplicate prefab: {existingPrefabs[i].name}");
                    Destroy(existingPrefabs[i]);
                }
            }

            // After cleanup, ensure 'instantiatedPrefab' is correctly set if it wasn't already,
            // and update 'isPrefabActive' based on the kept object's state.
            if (instantiatedPrefab == null && objectToKeep != null)
            {
                instantiatedPrefab = objectToKeep;
                isPrefabActive = instantiatedPrefab.activeInHierarchy; // Reflect its current active state
            }
        }
    }

    /// <summary>
    /// Toggles the visibility/existence of the assigned prefab.
    /// When activated, it ensures only one instance of the prefab exists.
    /// When deactivated, it destroys the current instance.
    /// This method should be called by a UI Button's OnClick event.
    /// </summary>
    public void TogglePrefab()
    {
        // Safety check: ensure the prefab is assigned in the Inspector.
        if (prefabToToggle == null)
        {
            Debug.LogWarning("Prefab to toggle is not assigned in the Inspector. Cannot toggle.");
            return; // Do nothing if the prefab is not assigned
        }

        // Always run cleanup before proceeding, in case duplicates appeared between calls or scene loads.
        CleanUpExistingInstances();

        // If the prefab is currently active (instantiated and managed by this script)...
        if (isPrefabActive && instantiatedPrefab != null)
        {
            // Deactivate it first for immediate visual feedback.
            instantiatedPrefab.SetActive(false);
            // Then destroy the instance.
            Destroy(instantiatedPrefab);
            instantiatedPrefab = null; // Clear the reference as it's destroyed.
            isPrefabActive = false;
            Debug.Log("Prefab toggled OFF and destroyed.");
        }
        // If the prefab is not active...
        else // (!isPrefabActive)
        {
            // After CleanUpExistingInstances(), 'instantiatedPrefab' will either be null (no instance found/kept)
            // or refer to the single existing instance.
            if (instantiatedPrefab == null)
            {
                // If no instance exists, instantiate a new one.
                instantiatedPrefab = Instantiate(prefabToToggle);
                // Optionally, if this prefab should persist across scene loads, uncomment the line below:
                // DontDestroyOnLoad(instantiatedPrefab);
                Debug.Log($"Instantiated new prefab: {instantiatedPrefab.name}");
            }
            else
            {
                // If an instance already exists (found and kept by CleanUpExistingInstances), use it.
                Debug.Log($"Using existing prefab: {instantiatedPrefab.name}");
            }

            // Ensure the managed prefab is active.
            instantiatedPrefab.SetActive(true);
            isPrefabActive = true;
            Debug.Log("Prefab toggled ON.");
        }
    }
}

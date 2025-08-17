using UnityEngine;
using UnityEngine.UI; // Required for UI elements like Image
using System.Collections; // Required for Coroutines (IEnumerator)
using System.Collections.Generic;

/// <summary>
/// A simple class to hold all relevant data for an item in the inventory.
/// NOTE: We no longer store the prefab here to make the system more robust.
/// </summary>
[System.Serializable]
public class InventoryItem
{
    public Sprite itemSprite;
    public ItemRarity rarity;

    public InventoryItem(Sprite sprite, ItemRarity r)
    {
        itemSprite = sprite;
        rarity = r;
    }
}

/// <summary>
/// Manages the player's inventory, including adding, swapping, and saving item counts.
/// Also updates the inventory UI display.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    [Tooltip("The list of items the player is currently carrying.")]
    public List<InventoryItem> items = new List<InventoryItem>();
    [Tooltip("The maximum number of items the player can carry.")]
    public int inventorySize = 4;

    [Header("UI Connections")]
    [Tooltip("Drag the GameObject that has the UIManager script on it here.")]
    public UIManager uiManager;
    [Tooltip("Drag the UI Image elements for your inventory slots here.")]
    public List<Image> inventoryUISlots; // List to hold the UI Images for the inventory.

    [Header("Item Prefab Database")]
    [Tooltip("Drag the 'Common' gift prefab here.")]
    public GameObject commonItemPrefab;
    [Tooltip("Drag the 'Uncommon' gift prefab here.")]
    public GameObject uncommonItemPrefab;
    [Tooltip("Drag the 'Rare' gift prefab here.")]
    public GameObject rareItemPrefab;

    [Header("Spawning Animation Settings")]
    [Tooltip("The final scale of the dropped item (e.g., 0.05 for 20x smaller).")]
    public float finalScale = 0.05f;
    [Tooltip("How much bigger the item gets during the 'overshoot' part of the animation (e.g., 1.2 for 20% bigger).")]
    public float overshootMultiplier = 1.2f;
    [Tooltip("How long the spawn animation takes in seconds.")]
    public float animationDuration = 0.5f;
    [Tooltip("How long the dropped item is non-interactive after spawning.")]
    public float invulnerabilityDuration = 1.5f;


    void Start()
    {
        // Update the UI at the start of the game to show any initial items.
        UpdateInventoryUI();
    }

    public bool IsFull()
    {
        return items.Count >= inventorySize;
    }

    /// <summary>
    /// Tries to add an item. If the inventory is full, it triggers the swap dialog.
    /// </summary>
    public void TryAddItem(ItemData newItemData)
    {
        if (!IsFull())
        {
            // We only need the sprite and rarity now.
            items.Add(new InventoryItem(newItemData.itemSprite, newItemData.rarity));
            RecalculateAndSaveRarityCounts();
            UpdateInventoryUI(); // Update the UI after adding an item.
            Debug.Log($"Added {newItemData.rarity} item. Inventory now has {items.Count} items.");
            Destroy(newItemData.gameObject);
        }
        else
        {
            int slotToSwap = 0; 
            InventoryItem itemToReplace = items[slotToSwap];
            
            uiManager.ShowSwapDialog(newItemData, itemToReplace, () => {
                SwapItem(slotToSwap, newItemData);
            });
        }
    }

    /// <summary>
    /// Swaps an item in a specific inventory slot with a new item from the ground.
    /// </summary>
    public void SwapItem(int slotIndex, ItemData newItemData)
    {
        if (slotIndex < 0 || slotIndex >= items.Count) return;

        InventoryItem itemToDrop = items[slotIndex];
        
        // Determine which prefab to spawn based on the rarity of the item being dropped.
        GameObject prefabToSpawn = null;
        switch (itemToDrop.rarity)
        {
            case ItemRarity.Common:
                prefabToSpawn = commonItemPrefab;
                break;
            case ItemRarity.Uncommon:
                prefabToSpawn = uncommonItemPrefab;
                break;
            case ItemRarity.Rare:
                prefabToSpawn = rareItemPrefab;
                break;
        }

        if (prefabToSpawn == null)
        {
            Debug.LogError($"Cannot drop item of rarity '{itemToDrop.rarity}'. Its prefab is not assigned in the PlayerInventory's 'Item Prefab Database'.");
        }
        else
        {
            // --- NEW ANIMATED SPAWN LOGIC ---
            // Calculate a safe position away from the player (this script's transform).
            Vector2 randomDirection = Random.insideUnitCircle.normalized; // Get a random direction
            float safeDistance = 2.0f; // Define a safe distance from the player
            Vector3 targetDropPosition = transform.position + new Vector3(randomDirection.x, randomDirection.y, 0) * safeDistance;
            
            // Start a coroutine to handle the spawning animation.
            StartCoroutine(SpawnWithGrowth(prefabToSpawn, targetDropPosition));
        }

        // Finish the swap
        Destroy(newItemData.gameObject);
        items[slotIndex] = new InventoryItem(newItemData.itemSprite, newItemData.rarity);
        Debug.Log($"Swapped item in slot {slotIndex} with new {newItemData.rarity} item.");

        RecalculateAndSaveRarityCounts();
        UpdateInventoryUI(); // Update the UI after swapping an item.
    }

    /// <summary>
    /// Spawns an item with a "growth" animation from the player's position to a target position.
    /// </summary>
    private IEnumerator SpawnWithGrowth(GameObject prefab, Vector3 targetPosition)
    {
        // 1. Instantiate the object at the player's position, but invisible and tiny.
        GameObject droppedObject = Instantiate(prefab, transform.position, Quaternion.identity);
        droppedObject.transform.localScale = Vector3.zero;

        // Temporarily disable its collider to prevent immediate pickup.
        Collider2D col = droppedObject.GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        float elapsedTime = 0f;

        Vector3 startPosition = transform.position;
        Vector3 finalScaleVector = new Vector3(finalScale, finalScale, finalScale);
        Vector3 overshootScale = finalScaleVector * overshootMultiplier;

        // Define the time at which the animation reaches its peak size
        float peakTime = animationDuration * 0.7f;

        // 2. Animate its position and scale over time.
        while (elapsedTime < animationDuration)
        {
            if (this == null || droppedObject == null)
            {
                yield break; // Exit the coroutine safely
            }

            // Animate position linearly over the whole duration
            droppedObject.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / animationDuration);

            // Animate scale in two parts for the overshoot effect
            if (elapsedTime < peakTime)
            {
                // Part 1: Grow from zero to overshoot scale
                float t = elapsedTime / peakTime;
                droppedObject.transform.localScale = Vector3.Lerp(Vector3.zero, overshootScale, t);
            }
            else
            {
                // Part 2: Shrink from overshoot scale to final scale
                float t = (elapsedTime - peakTime) / (animationDuration - peakTime);
                droppedObject.transform.localScale = Vector3.Lerp(overshootScale, finalScaleVector, t);
            }

            elapsedTime += Time.deltaTime;
            yield return null; // Wait for the next frame
        }

        // 3. Ensure it ends at the exact target position and scale.
        if (droppedObject != null)
        {
           droppedObject.transform.position = targetPosition;
           droppedObject.transform.localScale = finalScaleVector;
           Debug.Log($"Successfully dropped and animated '{droppedObject.name}' to position {targetPosition}.");
           
           // Start a new coroutine to re-enable the collider after a delay.
           if (col != null)
           {
               StartCoroutine(EnableColliderAfterDelay(col, invulnerabilityDuration));
           }
        }
    }

    /// <summary>
    /// Re-enables an item's collider after a specified delay.
    /// </summary>
    private IEnumerator EnableColliderAfterDelay(Collider2D itemCollider, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (itemCollider != null) // Check if the item still exists
        {
            itemCollider.enabled = true;
            Debug.Log($"Collider re-enabled for {itemCollider.gameObject.name}.");
        }
    }

    /// <summary>
    /// Updates the UI Images to reflect the current items in the inventory.
    /// </summary>
    public void UpdateInventoryUI()
    {
        for (int i = 0; i < inventoryUISlots.Count; i++)
        {
            // Check if there is an item for this slot.
            if (i < items.Count)
            {
                // There is an item, so enable the Image and set its sprite.
                inventoryUISlots[i].enabled = true;
                inventoryUISlots[i].sprite = items[i].itemSprite;
            }
            else
            {
                // There is no item for this slot, so disable the Image.
                inventoryUISlots[i].enabled = false;
            }
        }
    }

    /// <summary>
    /// This method provides a robust way to keep PlayerPrefs in sync with the inventory.
    /// </summary>
    public void RecalculateAndSaveRarityCounts()
    {
        int commonCount = 0;
        int uncommonCount = 0;
        int rareCount = 0;

        foreach (var item in items)
        {
            if (item.rarity == ItemRarity.Common) commonCount++;
            else if (item.rarity == ItemRarity.Uncommon) uncommonCount++;
            else if (item.rarity == ItemRarity.Rare) rareCount++;
        }

        PlayerPrefs.SetInt("commonGift", commonCount);
        PlayerPrefs.SetInt("uncommonGift", uncommonCount);
        PlayerPrefs.SetInt("rareGift", rareCount);
        PlayerPrefs.Save();

        Debug.Log($"Inventory counts recalculated: Common={commonCount}, Uncommon={uncommonCount}, Rare={rareCount}");
    }
}

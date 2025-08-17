using UnityEngine;

/// <summary>
/// This script must be on an object that also has an ItemData component.
/// </summary>
[RequireComponent(typeof(ItemData))]
public class ItemCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();
            ItemData itemData = GetComponent<ItemData>();

            if (playerInventory != null && itemData != null)
            {
                // Let the inventory handle all the logic.
                playerInventory.TryAddItem(itemData);

                // IMPORTANT: Do NOT destroy the gameObject here. The PlayerInventory
                // will destroy it only after a successful pickup or swap. This prevents
                // the item from disappearing if the player cancels the swap.
            }
        }
    }
}

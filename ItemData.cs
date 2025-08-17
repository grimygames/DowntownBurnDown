using UnityEngine;

/// <summary>
/// Defines the rarity of an item. Using an enum is clean and prevents typos.
/// </summary>
public enum ItemRarity { Common, Uncommon, Rare }

/// <summary>
/// This component holds the essential data for any collectible item.
/// Attach this to your item prefabs.
/// </summary>
public class ItemData : MonoBehaviour
{
    [Tooltip("Set the rarity of this item (Common, Uncommon, or Rare).")]
    public ItemRarity rarity;

    [Tooltip("The sprite that represents this item in the UI and inventory.")]
    public Sprite itemSprite;

    [Tooltip("Drag this item's own prefab here. This is used for dropping the item back into the world.")]
    public GameObject itemPrefab;

    void Awake()
    {
        if (itemSprite == null)
        {
            itemSprite = GetComponent<SpriteRenderer>()?.sprite;
        }

        if (itemSprite == null)
        {
            Debug.LogError("ItemData on " + gameObject.name + " is missing an itemSprite!", this);
        }
        if (itemPrefab == null)
        {
            Debug.LogError("ItemData on " + gameObject.name + " is missing its itemPrefab reference!", this);
        }
    }
}

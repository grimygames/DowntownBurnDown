using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AmmoDisplay : MonoBehaviour
{
    public int maxAmmoSlots = 3;
    public GameObject ammoSlotPrefab; // Prefab for an empty ammo slot RawImage
    public Texture2D filledAmmoTexture;   // Texture to show when an ammo slot is filled
    public Transform ammoSlotParent;  // Parent transform to hold the ammo slots
    private List<RawImage> ammoSlots = new List<RawImage>();

    private const string AmmoSaveKey = "PlayerAmmo";

    private void Start()
    {
        InitializeAmmoSlots();
        UpdateAmmoDisplay(PlayerPrefs.GetInt(AmmoSaveKey, 0));
    }

    private void InitializeAmmoSlots()
    {
        // Clear any existing ammo slots
        foreach (Transform child in ammoSlotParent)
        {
            Destroy(child.gameObject);
        }
        ammoSlots.Clear();

        // Create the initial ammo slots
        for (int i = 0; i < maxAmmoSlots; i++)
        {
            GameObject newSlot = Instantiate(ammoSlotPrefab, ammoSlotParent);
            RawImage slotImage = newSlot.GetComponent<RawImage>();
            if (slotImage != null)
            {
                ammoSlots.Add(slotImage);
                // Initially set all slots to empty (assuming the prefab has an empty texture or is disabled)
            }
            else
            {
                Debug.LogError("Ammo slot prefab does not have a RawImage component!");
            }
        }
    }

    public void UpdateAmmoDisplay(int currentAmmo)
    {
        // Ensure the number of filled slots doesn't exceed the total number of slots
        currentAmmo = Mathf.Clamp(currentAmmo, 0, maxAmmoSlots);

        for (int i = 0; i < ammoSlots.Count; i++)
        {
            if (i < currentAmmo)
            {
                ammoSlots[i].texture = filledAmmoTexture;
                ammoSlots[i].enabled = true; // Make sure the image is visible
            }
            else
            {
                // Revert to the empty state (you might need to disable the RawImage if your prefab doesn't have an empty texture)
                if (ammoSlotPrefab.GetComponent<RawImage>() != null)
                {
                   ammoSlots[i].texture = null; // Or set to an empty texture if you have one
                }
                else
                {
                    ammoSlots[i].enabled = false;
                }
            }
        }
    }

    // This function can be called from other scripts (like your BuyAmmo script)
    // whenever the ammo count changes.
    public void OnAmmoChanged()
    {
        UpdateAmmoDisplay(PlayerPrefs.GetInt(AmmoSaveKey, 0));
    }

    // Optional: You might want to reset the display if the player loses all ammo
    public void ResetAmmoDisplay()
    {
        UpdateAmmoDisplay(0);
    }
}
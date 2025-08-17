using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MolotovDisplay : MonoBehaviour
{
    public int maxMolotovs = 3; // Adjust as needed
    public GameObject molotovSlotPrefab; // Prefab for an empty molotov slot RawImage
    public Texture2D filledMolotovTexture;   // Texture for a filled molotov slot
    public Transform molotovSlotParent;  // Parent to hold the molotov slots
    private List<RawImage> molotovSlots = new List<RawImage>();

    private const string MolotovSaveKey = "PlayerMolotov"; // Key to save molotov count

    private void Start()
    {
        InitializeMolotovSlots();
        UpdateMolotovDisplay(PlayerPrefs.GetInt(MolotovSaveKey, 0));
    }

    private void InitializeMolotovSlots()
    {
        // Clear any existing slots
        foreach (Transform child in molotovSlotParent)
        {
            Destroy(child.gameObject);
        }
        molotovSlots.Clear();

        // Create the initial molotov slots
        for (int i = 0; i < maxMolotovs; i++)
        {
            GameObject newSlot = Instantiate(molotovSlotPrefab, molotovSlotParent);
            RawImage slotImage = newSlot.GetComponent<RawImage>();
            if (slotImage != null)
            {
                molotovSlots.Add(slotImage);
                // Assuming prefab has an empty state (either no texture or is disabled)
            }
            else
            {
                Debug.LogError("Molotov slot prefab does not have a RawImage component!");
            }
        }
    }

    public void UpdateMolotovDisplay(int currentMolotovs)
    {
        currentMolotovs = Mathf.Clamp(currentMolotovs, 0, maxMolotovs);

        for (int i = 0; i < molotovSlots.Count; i++)
        {
            if (i < currentMolotovs)
            {
                molotovSlots[i].texture = filledMolotovTexture;
                molotovSlots[i].enabled = true;
            }
            else
            {
                if (molotovSlotPrefab.GetComponent<RawImage>() != null)
                {
                    molotovSlots[i].texture = null; // Or set to an empty texture
                }
                else
                {
                    molotovSlots[i].enabled = false;
                }
            }
        }
    }

    // Call this from other scripts when the molotov count changes
    public void OnMolotovChanged()
    {
        UpdateMolotovDisplay(PlayerPrefs.GetInt(MolotovSaveKey, 0));
    }

    // Optional: Reset the display
    public void ResetMolotovDisplay()
    {
        UpdateMolotovDisplay(0);
    }
}
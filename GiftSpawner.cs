using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro; // Required for TextMeshPro

/// <summary>
/// This script handles spawning gift buttons into designated UI slots based on
/// the number of items of each rarity the player has collected. It reads counts
/// from PlayerPrefs, which should be set by the PlayerInventory script.
/// </summary>
public class GiftSpawner : MonoBehaviour
{
    [Header("UI Setup")]
    [Tooltip("An array of all the UI positions where gift buttons can be spawned.")]
    public Transform[] spawnPoints;

    [Header("Button Prefabs")]
    [Tooltip("A list of all possible 'Common' gift button prefabs.")]
    public Button[] commonButtonPrefabs;
    [Tooltip("A list of all possible 'Uncommon' gift button prefabs.")]
    public Button[] uncommonButtonPrefabs;
    [Tooltip("A list of all possible 'Rare' gift button prefabs.")]
    public Button[] rareButtonPrefabs;

    [Header("New Gift Feedback")]
    [Tooltip("The TextMeshPro element for the 'New Gift!' message.")]
    public TextMeshProUGUI newGiftText;
    [Tooltip("The particle effect prefab to spawn on new gift buttons.")]
    public GameObject newGiftParticlePrefab;

    // Constants for PlayerPrefs keys to avoid typos.
    private const string SpawnedNameKeyPrefix = "spawnedGift_Name_";
    private const string SpawnedRarityKeyPrefix = "spawnedGift_Rarity_";
    private const string IsNewGiftKeyPrefix = "isNewGift_";
    private const string ScoreKey = "Score";

    private CanvasGroup newGiftTextCanvasGroup;

    private void Start()
    {
        Debug.Log("--- GiftSpawner Start ---");

        if (newGiftText != null)
        {
            newGiftTextCanvasGroup = newGiftText.GetComponent<CanvasGroup>() ?? newGiftText.gameObject.AddComponent<CanvasGroup>();
            newGiftTextCanvasGroup.alpha = 0;
        }

        var occupiedSpawnPoints = new Dictionary<int, string>();
        LoadExistingButtons(occupiedSpawnPoints);
        var giftsToSpawn = GetNewGiftsFromPlayerPrefs();
        SpawnNewButtons(giftsToSpawn, occupiedSpawnPoints);

        PlayerPrefs.SetInt("commonGift", 0);
        PlayerPrefs.SetInt("uncommonGift", 0);
        PlayerPrefs.SetInt("rareGift", 0);
        PlayerPrefs.Save();
        Debug.Log("Gift counts have been reset in PlayerPrefs.");
    }

    private void LoadExistingButtons(Dictionary<int, string> occupiedSpawnPoints)
    {
        Debug.Log("Loading existing buttons...");
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            string prefabName = PlayerPrefs.GetString(SpawnedNameKeyPrefix + i, "");
            if (string.IsNullOrEmpty(prefabName)) continue;

            string rarityStr = PlayerPrefs.GetString(SpawnedRarityKeyPrefix + i, "");
            Button prefabToInstantiate = FindPrefab(prefabName, (ItemRarity)System.Enum.Parse(typeof(ItemRarity), rarityStr));

            if (prefabToInstantiate != null)
            {
                Debug.Log($"Found saved button '{prefabName}' in slot {i}. Re-instantiating.");
                Button buttonInstance = Instantiate(prefabToInstantiate, spawnPoints[i].position, spawnPoints[i].rotation, spawnPoints[i]);
                occupiedSpawnPoints[i] = prefabName;

                // Check if this loaded gift is "new" and add particles if it is.
                if (PlayerPrefs.GetInt(IsNewGiftKeyPrefix + i, 0) == 1)
                {
                    SetupNewGiftButton(buttonInstance, i);
                }
            }
        }
    }

    private List<KeyValuePair<ItemRarity, Button>> GetNewGiftsFromPlayerPrefs()
    {
        var gifts = new List<KeyValuePair<ItemRarity, Button>>();
        AddGiftsToList(gifts, "commonGift", ItemRarity.Common, commonButtonPrefabs);
        AddGiftsToList(gifts, "uncommonGift", ItemRarity.Uncommon, uncommonButtonPrefabs);
        AddGiftsToList(gifts, "rareGift", ItemRarity.Rare, rareButtonPrefabs);
        Debug.Log($"Found {gifts.Count} total gifts to spawn from PlayerPrefs.");
        return gifts;
    }

    private void AddGiftsToList(List<KeyValuePair<ItemRarity, Button>> giftList, string key, ItemRarity rarity, Button[] prefabs)
    {
        int count = PlayerPrefs.GetInt(key, 0);
        if (count > 0)
        {
            Debug.Log($"Found {count} gift(s) of rarity '{rarity}'.");
        }
        for (int i = 0; i < count; i++)
        {
            if (prefabs != null && prefabs.Length > 0)
            {
                giftList.Add(new KeyValuePair<ItemRarity, Button>(rarity, prefabs[Random.Range(0, prefabs.Length)]));
            }
        }
    }

    private void SpawnNewButtons(List<KeyValuePair<ItemRarity, Button>> giftsToSpawn, Dictionary<int, string> occupiedSpawnPoints)
    {
        int score = PlayerPrefs.GetInt(ScoreKey, 0);
        List<string> newGiftNames = new List<string>();
        int duplicatesFound = 0;

        foreach (var gift in giftsToSpawn)
        {
            Debug.Log($"Attempting to spawn a '{gift.Key}' gift with prefab name '{gift.Value.name}'.");
            if (occupiedSpawnPoints.ContainsValue(gift.Value.name))
            {
                Debug.Log($"Gift '{gift.Value.name}' already exists on the board. Incrementing score instead.");
                duplicatesFound++;
                score++;
            }
            else
            {
                int? emptySlot = FindEmptySpawnPoint(occupiedSpawnPoints);
                if (emptySlot.HasValue)
                {
                    int slotIndex = emptySlot.Value;
                    Debug.Log($"Found empty slot at index {slotIndex}. Spawning button...");
                    Button buttonInstance = Instantiate(gift.Value, spawnPoints[slotIndex].position, spawnPoints[slotIndex].rotation, spawnPoints[slotIndex]);
                    
                    PlayerPrefs.SetString(SpawnedNameKeyPrefix + slotIndex, gift.Value.name);
                    PlayerPrefs.SetString(SpawnedRarityKeyPrefix + slotIndex, gift.Key.ToString());
                    PlayerPrefs.SetInt(IsNewGiftKeyPrefix + slotIndex, 1); // Mark as new

                    occupiedSpawnPoints[slotIndex] = gift.Value.name;
                    newGiftNames.Add(gift.Value.name);
                    
                    SetupNewGiftButton(buttonInstance, slotIndex);
                }
                else
                {
                    Debug.LogWarning("No empty slots available to spawn new gift. It will be lost.");
                }
            }
        }

        // Show feedback based on what happened.
        if (newGiftNames.Count > 0)
        {
            string allNewGifts = string.Join(", ", newGiftNames);
            StartCoroutine(ShowFeedback($"New Gifts Unlocked!\n{allNewGifts}"));
        }
        else if (duplicatesFound > 0)
        {
            StartCoroutine(ShowFeedback($"Found {duplicatesFound} Duplicate(s)\n+ {duplicatesFound} Score!"));
        }

        PlayerPrefs.SetInt(ScoreKey, score);
        PlayerPrefs.Save();
    }

    private void SetupNewGiftButton(Button buttonInstance, int slotIndex)
    {
        GiftButton giftButton = buttonInstance.GetComponent<GiftButton>();
        if (giftButton != null)
        {
            giftButton.spawnPointIndex = slotIndex;

            // If the particle prefab is assigned in the inspector, spawn it.
            if (newGiftParticlePrefab != null)
            {
                Debug.Log($"Spawning particle effect for new gift '{buttonInstance.name}' at slot {slotIndex}. If you see this but no particles, check the particle prefab's Renderer settings (Sorting Layer, Order in Layer).");
                GameObject particles = Instantiate(newGiftParticlePrefab, buttonInstance.transform.position, Quaternion.identity, buttonInstance.transform);
                giftButton.particleEffectInstance = particles;
            }
            else
            {
                Debug.LogWarning("Cannot spawn particle effect: 'New Gift Particle Prefab' is not assigned in the GiftSpawner Inspector.");
            }
        }
    }

    private IEnumerator ShowFeedback(string message)
    {
        if (newGiftTextCanvasGroup == null)
        {
            Debug.LogWarning("Cannot show feedback: 'New Gift Text' is not assigned in the GiftSpawner Inspector.");
            yield break;
        }
        
        newGiftText.text = message;

        // Fade in
        float duration = 0.5f;
        float elapsedTime = 0;
        while(elapsedTime < duration)
        {
            newGiftTextCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        newGiftTextCanvasGroup.alpha = 1;

        // Wait
        yield return new WaitForSeconds(2.5f);

        // Fade out
        elapsedTime = 0;
        while(elapsedTime < duration)
        {
            newGiftTextCanvasGroup.alpha = Mathf.Lerp(1, 0, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        newGiftTextCanvasGroup.alpha = 0;
    }

    private int? FindEmptySpawnPoint(Dictionary<int, string> occupied)
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (!occupied.ContainsKey(i)) return i;
        }
        return null;
    }

    private Button FindPrefab(string name, ItemRarity rarity)
    {
        Button[] searchArray = rarity switch {
            ItemRarity.Common => commonButtonPrefabs,
            ItemRarity.Uncommon => uncommonButtonPrefabs,
            ItemRarity.Rare => rareButtonPrefabs,
            _ => null
        };
        return searchArray?.FirstOrDefault(p => p.name == name);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemovePrefabsWithTag : MonoBehaviour
{
    public void Start()
    {
        GameObject[] prefabsWithTag = GameObject.FindGameObjectsWithTag("Item");
        int removedCount = 0;

        foreach (GameObject prefab in prefabsWithTag)
        {
            DestroyImmediate(prefab);
            removedCount++;
        }

        Debug.Log("Removed " + removedCount + " prefabs with the tag 'Item'.");
    }
}

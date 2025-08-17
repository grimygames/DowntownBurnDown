using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class pickUpMolotov : MonoBehaviour
{
    public int molotovToGive = 3;

    void Start()
    {
        // We don't need to find the TopDownShooting script here anymore
        // as we'll be accessing it through the static instance.
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (TopDownShooting.instance != null)
            {
                TopDownShooting.instance.AddMolotov(molotovToGive);
                Debug.Log("Picked up " + molotovToGive + " molotov");

                // TopDownShooting.instance.AddMolotov(molotovsToGive); // If you add molotovs later
                // Debug.Log("Picked up " + molotovsToGive + " molotov.");

                Destroy(gameObject); // Destroy the pickup item
            }
            else
            {
                Debug.LogError("TopDownShooting.instance is null! Make sure the TopDownShooting script has a static instance set.");
            }
        }
    }
}
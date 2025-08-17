using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpDiamond : MonoBehaviour
{
     public int Dpoints = 10;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            CollectDiamond.instance.AddDiamond(Dpoints);
            Destroy(gameObject);
        }
    }
}

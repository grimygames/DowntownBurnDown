using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayCoinBag : MonoBehaviour
{
     public TextMeshProUGUI scoreText;

    void Update()
    {
        int savedScore = PlayerPrefs.GetInt("Score", 0); // Get the saved score from PlayerPrefs, defaulting to 0 if not found
        scoreText.text = "Coin Bag: " + savedScore;
    }
}

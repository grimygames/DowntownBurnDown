using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollectScore : MonoBehaviour
{
	public static CollectScore instance;
	public Text scoreText;
	public Text coinCollectionText;
    public int score = 0;

    void Start()   

    {
		instance = this;
		score = 0;
        UpdateScore();
		
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateScore();
    }

    void UpdateScore()
    {
        scoreText.text = "Coin = " + score;
		coinCollectionText.text = "Coin Bag = " + PlayerPrefs.GetInt("Score", 0);
		// 
    }
	
	public void AddCoinBag()
	{
			int totalScore = PlayerPrefs.GetInt("Score", 0) + score;
			PlayerPrefs.SetInt("Score", totalScore);
			coinCollectionText.text = "Coin Bag = " + totalScore;
			score = 0;
			UpdateScore();
	}
}

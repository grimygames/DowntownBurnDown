using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CollectDiamond : MonoBehaviour
{
	public static CollectDiamond instance;
	public Text diamondText;
    public int Dscore = 0;

    void Start()   

    {
		instance = this;
		Dscore = PlayerPrefs.GetInt("DiamondScore", 0);
        UpdateDiamond();
    }

    public void AddDiamond(int points)
    {
        Dscore += points;
        UpdateDiamond();
    }
	 public void SubtractDiamond(int Dpoints)
    {
        Dscore -= Dpoints;
        UpdateDiamond();
    }

    void UpdateDiamond()
    {
        diamondText.text = "Diamond = " + Dscore;
		PlayerPrefs.SetInt("DiamondScore", Dscore);
    }
}

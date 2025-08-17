using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class buttonNo : MonoBehaviour
{
	public PlayerController buttonNoOnPlayer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	    public void StayInLevel()
    {
        Time.timeScale = 1; // Resume the game
		buttonNoOnPlayer.CanvasOff();
    }
}

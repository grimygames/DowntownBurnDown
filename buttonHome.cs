using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class buttonHome : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	  public void ContinueToNextScene(string sceneName)
    {
        Time.timeScale = 1; // Resume the game
        CollectScore.instance.AddCoinBag();
		SceneManager.LoadScene(sceneName);
		
    }
	
}

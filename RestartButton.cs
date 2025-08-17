using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RestartButton : MonoBehaviour
{
	[SerializeField] private Button  button;
    // Start is called before the first frame update
    void Start()
	{
    button.onClick.AddListener(RestartGame);
	}

    // Update is called once per frame
    void Update()
    {
        
    }
	public void RestartGame()
{
    // Reload the current scene
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
		if (Time.timeScale == 0f)
    {
        Time.timeScale = 1f;
	}
}
}

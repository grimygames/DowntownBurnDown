using UnityEngine;

public class pauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // Assign your pause menu UI GameObject in the Inspector
    public bool isPaused = false;

    void Start()
    {
        pauseMenuUI.SetActive(false); // Ensure the menu is initially hidden
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // Resume normal time flow
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Pause the game
        isPaused = true;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject pausePanel;
    public GameObject pauseButton;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 0f;
        startPanel.SetActive(true);
        pausePanel.SetActive(false);
        pauseButton.SetActive(false);
    }

    public void StartGame()
    {
        startPanel.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Game.....");
        Application.Quit();
    }
}

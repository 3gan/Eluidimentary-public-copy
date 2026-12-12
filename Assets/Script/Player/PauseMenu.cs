using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] public GameObject PauseScreen;

    public static bool isPaused;

    private PlayerMovement player;

    public GameObject dialogue;
    void Start()
    {
        PauseScreen.SetActive(false);
        player = FindAnyObjectByType<PlayerMovement>();
    }
    public void Update()
    {
        if (!dialogue.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }

    }
    public void PauseGame()
    {
        PauseScreen.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void ResumeGame()
    {
        PauseScreen.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void Leave()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void TextPauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
    }
    public void TextResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }
}

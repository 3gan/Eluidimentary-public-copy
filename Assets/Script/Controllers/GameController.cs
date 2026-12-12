using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class GameController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("DemoLevel");
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    public void Restart()
    {
        Time.timeScale = 01;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
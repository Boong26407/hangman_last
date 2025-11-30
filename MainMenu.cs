using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
  
        SceneManager.LoadScene("DifficultySelector");
    }

    public void QuitGame()
    {
        Debug.Log("Game exited");
        Application.Quit();
    }
}
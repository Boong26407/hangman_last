using UnityEngine;
using UnityEngine.SceneManagement;

public class DifficultySelector: MonoBehaviour
{
    public static int wordLength = 3;   

    public void Easy()
    {
        wordLength = 3;                 
        SceneManager.LoadScene("SampleScene");
    }

    public void Medium()
    {
        wordLength = 4;                 
        SceneManager.LoadScene("SampleScene");
    }

    public void Hard()
    {
        wordLength = 5;                 
        SceneManager.LoadScene("SampleScene");
    }}
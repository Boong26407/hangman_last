using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ButtonSound : MonoBehaviour
{
    public AudioSource clickSound;
    public string sceneToLoad = "DifficultySelector"; 

    public void OnPlayButtonClicked()
    {
        if (clickSound != null)
        {
            clickSound.Play();
            StartCoroutine(LoadAfterSound());
        }
        else
        {
        
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    private IEnumerator LoadAfterSound()
    {
        
        yield return new WaitForSeconds(clickSound.clip.length);

        SceneManager.LoadScene(sceneToLoad);
    }
}
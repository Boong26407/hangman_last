using UnityEngine;

public class Soundeffect: MonoBehaviour
{
    public AudioSource audioSource;     
    public AudioClip correctSound;       
    public AudioClip wrongSound;        

    void Start()
    {
        
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void CheckGuess(char guess)
    {
        if (IsCorrectGuess(guess))
        {
            
            audioSource.PlayOneShot(correctSound);
        }
        else
        {
            
            audioSource.PlayOneShot(wrongSound);
        }
    }

    bool IsCorrectGuess(char guess)
    {
        
        return false; 
    }
}
using UnityEngine;
using System.Collections;
public class GhostWhisper : MonoBehaviour
{
    public AudioSource ghostAudio; 
    public float interval = 5f;    

    private void Start()
    {
        StartCoroutine(PlayGhostSound());
    }

    IEnumerator PlayGhostSound()
    {
        while (true)
        {
            ghostAudio.Play();
            yield return new WaitForSeconds(interval);
        }
    }
}

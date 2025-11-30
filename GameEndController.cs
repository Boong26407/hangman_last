using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameEndController : MonoBehaviour
{
    [Header("Jumpscare Settings")]
    public Image jumpImage;          
    public AudioSource jumpSound;    
    public float jumpScaleSpeed = 10f;
    public float jumpShakeStrength = 10f;
    public float jumpDuration = 1.2f;

    void Start()
    {
        jumpImage.gameObject.SetActive(false);
    }
    public void TriggerLose()
    {
        StartCoroutine(JumpscareRoutine());
    }

    IEnumerator JumpscareRoutine()
    {
        jumpImage.gameObject.SetActive(true);
        jumpImage.color = new Color(1,1,1,0);  
        jumpImage.rectTransform.localScale = Vector3.one * 0.3f;

        jumpSound.Play();

        float timer = 0f;

        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(0, 1, timer * 2f);
            jumpImage.color = new Color(1,1,1,alpha);

            jumpImage.rectTransform.localScale += Vector3.one * jumpScaleSpeed * Time.deltaTime;
            if (jumpDuration - timer < 0.2f)
            {
                    Vector3 shake = new Vector3(
                    Random.Range(-jumpShakeStrength, jumpShakeStrength),
                    Random.Range(-jumpShakeStrength, jumpShakeStrength),
                    0
                );
                jumpImage.rectTransform.localPosition = shake;
            }

            yield return null;
        }
        yield return new WaitForSeconds(1.2f);
        SceneManager.LoadScene("MainMenu");
    }
    public void TriggerWin(TMP_Text wordText)
    {
        StartCoroutine(WinBlinkRoutine(wordText));
    }

    IEnumerator WinBlinkRoutine(TMP_Text wordText)
    {
        float duration = 2f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.PingPong(Time.time * 4f, 1f);

            Color c = wordText.color;
            c.a = alpha;
            wordText.color = c;

            yield return null;
        }
        SceneManager.LoadScene("MainMenu");
    }
}
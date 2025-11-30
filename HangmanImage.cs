using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HangmanImage : MonoBehaviour
{
    public Image[] hangmanParts;
    private int wrongGuesses = 0;

    public void HideParts()
    {
        foreach (Image part in hangmanParts)
        {
            part.gameObject.SetActive(false);
        }
        wrongGuesses = 0;
    }

    public void nextPart()
    {
        if (wrongGuesses < hangmanParts.Length)
        {
            hangmanParts[wrongGuesses].gameObject.SetActive(true);
            wrongGuesses++;
        }
    }

    public void resetHangman()
    {
        wrongGuesses = 0;
        HideParts();
    }

}

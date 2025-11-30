using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HangmanGame : MonoBehaviour
{
    public TextMeshProUGUI WordText;
    public TextMeshProUGUI InforText;
    public TextMeshProUGUI GuessedText;
    public TextMeshProUGUI LivesText;
    public TMP_InputField InputLetter;
    public Button GuessButton;
    public Button RestartButton;
    public int maxLives = 6;
    public HangmanImage hangmanImage;

    public AudioSource audioSource;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public GameEndController endController;

    private string secretWord;
    private char[] displayChar;
    private HashSet<char> guessedLetters = new HashSet<char>();
    private int lives;
    private bool GameOver = false;
    private string[] words;
    private string randomWord;

    public List<Button> keyboardButtons;

    void Start()
    {
        loadWords();
        PickRandomWord();
        StartGame();
        RestartButton.interactable = true;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void StartGame()
    {
        secretWord = randomWord.ToUpper();
        displayChar = new char[secretWord.Length];
        for (int i = 0; i < secretWord.Length; i++)
            displayChar[i] = '_';

        guessedLetters.Clear();
        GameOver = false;
        lives = maxLives;

        UpdateWordText();
        UpdateGuessedText();
        UpdateLivesText();
        InforText.text = "Nhập 1 chữ cái!";
        GuessButton.interactable = true;

        InputLetter.text = "";
        InputLetter.ActivateInputField();
        hangmanImage.HideParts();

        if (keyboardButtons != null)
        {
            foreach (Button b in keyboardButtons)
                b.interactable = true;
        }
    }

    public void restartGame()
    {
        loadWords();
        PickRandomWord();
        StartGame();
    }

    void WrongGuess()
    {
        hangmanImage.nextPart();
    }

    public void ClickLetter(Button btn)
    {
        if (GameOver) return;

        string raw = btn.GetComponentInChildren<TextMeshProUGUI>().text;
        char g = char.ToUpperInvariant(raw[0]);

        btn.interactable = false;

        TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
        btnText.color = new Color(0.5f, 0.5f, 0.5f, 1f);

        if (guessedLetters.Contains(g))
        {
            InforText.text = $"Bạn đã nhập {g} rồi!";
            return;
        }

        guessedLetters.Add(g);
        UpdateGuessedText();

        bool found = false;
        for (int i = 0; i < secretWord.Length; i++)
        {
            if (secretWord[i] == g)
            {
                displayChar[i] = g;
                found = true;
            }
        }

        if (found)
        {
            InforText.text = $"Từ bí mật có {g}!";
            audioSource.PlayOneShot(correctSound);
        }
        else
        {
            lives--;
            InforText.text = "Sai rồi!";
            WrongGuess();
            UpdateLivesText();
            audioSource.PlayOneShot(wrongSound);
        }

        UpdateWordText();
        CheckWinLose();
    }

    public void Guessing()
    {
        if (GameOver) return;

        string raw = InputLetter.text.Trim();
        InputLetter.text = "";
        InputLetter.ActivateInputField();

        if (string.IsNullOrEmpty(raw) || raw.Length != 1)
        {
            InforText.text = "Hãy nhập đúng 1 chữ cái";
            return;
        }

        char g = char.ToUpperInvariant(raw[0]);

        if (!char.IsLetter(g))
        {
            InforText.text = "Chỉ được nhập chữ cái";
            return;
        }

        if (guessedLetters.Contains(g))
        {
            InforText.text = $"Bạn đã nhập {g} rồi!";
            return;
        }

        guessedLetters.Add(g);
        UpdateGuessedText();

        bool found = false;
        for (int i = 0; i < secretWord.Length; i++)
        {
            if (secretWord[i] == g)
            {
                displayChar[i] = g;
                found = true;
            }
        }

        if (found)
        {
            InforText.text = $"Từ bí mật có {g}!";
            audioSource.PlayOneShot(correctSound);
        }
        else
        {
            lives--;
            InforText.text = "Sai rồi!";
            WrongGuess();
            UpdateLivesText();
            audioSource.PlayOneShot(wrongSound);
        }

        UpdateWordText();
        CheckWinLose();
    }

    private void UpdateWordText()
    {
        WordText.text = string.Join(" ", displayChar);
    }

    private void UpdateGuessedText()
    {
        var list = guessedLetters.ToList();
        list.Sort();
        GuessedText.text = "Guessed: " + string.Join(", ", list);
    }

    private void UpdateLivesText()
    {
        LivesText.text = $"Lives : {lives}";
    }

    private void CheckWinLose()
    {
        if (!displayChar.Contains('_'))
        {
            GameOver = true;
            InforText.text = "Win!!!";
            GuessButton.interactable = false;

            if (endController != null)
                endController.TriggerWin(WordText);

            return;
        }

        if (lives <= 0)
        {
            GameOver = true;
            InforText.text = $"Thua!! Hahaha, đáp án là {secretWord}";
            for (int i = 0; i < secretWord.Length; i++)
                displayChar[i] = secretWord[i];
            UpdateWordText();
            GuessButton.interactable = false;

            if (endController != null)
                endController.TriggerLose();
        }
    }

    void loadWords()
    {
        TextAsset textFile = Resources.Load<TextAsset>("words");

        if (textFile == null)
        {
            Debug.Log("Text file chưa được load!");
            return;
        }

        words = textFile.text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
        for (int i = 0; i < words.Length; i++)
            words[i] = words[i].Trim();

        words = Array.FindAll(words, w => !string.IsNullOrEmpty(w));
    }

    void PickRandomWord()
    {
        if (words == null || words.Length == 0)
        {
            Debug.Log("Danh sách từ trống hoặc chưa load!");
            return;
        }

        int len = DifficultySelector.wordLength;

        var filtered = words.Where(w => w.Length == len).ToList();

        if (filtered.Count == 0)
        {
            Debug.Log($"Không có từ nào dài {len} → dùng random toàn bộ.");
            int fallback = UnityEngine.Random.Range(0, words.Length);
            randomWord = words[fallback];
            return;
        }

        int i = UnityEngine.Random.Range(0, filtered.Count);
        randomWord = filtered[i];
    }
}
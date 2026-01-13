using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class InputPromptUI : MonoBehaviour
{
    [Header("Parts")]
    [SerializeField] GameObject firstPart, secondPart, thirdPart;
    
    [Header("First Part")]
    [SerializeField] TMP_Text headerText;
    [SerializeField] TMP_InputField promptInput;
    [SerializeField] Button okButton;

    [Header("Second Part")]
    [SerializeField] Image loadingSpinner;

    [Header("Third Part")]
    [SerializeField] TMP_Text scoreText;

    [Header("Spinner Settings")]
    [SerializeField] private float spinSpeed = 180f;

    string randomWord;
    Action<string, string> onPromptSubmitted;

    void Awake()
    {
        okButton.onClick.AddListener(OnOkClicked);
    }

    void Update()
    {
        if (secondPart.activeSelf)
            loadingSpinner.transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
    }

    public void Initialize(Action<string, string> callback)
    {
        onPromptSubmitted = callback;
        randomWord = RandomWords.Instance.GetRandomWord();
        headerText.text = $"How would you infuse these cards with {randomWord}?";
        promptInput.text = "";
        ShowFirstPart();
    }

    void OnOkClicked()
    {
        var userInput = promptInput.text;
        onPromptSubmitted?.Invoke(userInput, randomWord);
        ShowSecondPart();
    }

    public void ShowFirstPart()
    {
        firstPart.SetActive(true);
        secondPart.SetActive(false);
        thirdPart.SetActive(false);
    }

    public void ShowSecondPart()
    {
        firstPart.SetActive(false);
        secondPart.SetActive(true);
        thirdPart.SetActive(false);
    }

    public void ShowResult(int score, int maxScore = 10)
    {
        firstPart.SetActive(false);
        secondPart.SetActive(false);
        thirdPart.SetActive(true);
        scoreText.text = $"Score: {score} / {maxScore}";
    }
}

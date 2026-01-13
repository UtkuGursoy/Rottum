using System.Collections.Generic;
using UnityEngine;

public class RandomWords : MonoBehaviour
{
    public static RandomWords Instance { get; private set; }

    [Header("Word List (you can edit in the Inspector)")]
    [SerializeField]
    private List<string> words = new List<string>
    {
        "Banana",
        "Watermelon",
        "Fire",
        "Ocean",
        "Dragon",
        "Shadow",
        "Mirror",
        "Moonlight",
        "Rocket",
        "Storm",
        "Jungle",
        "Galaxy",
        "Cactus",
        "Tornado",
        "Whisper",
        "Frost",
        "Thunder",
        "Candle",
        "Blizzard",
        "Vortex"
    };
    public IReadOnlyList<string> AllWords => words;

    private string _selectedWord;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        ShuffleWord();
    }

    public string GetRandomWord()
    {
        return _selectedWord;
    }

    public void ShuffleWord()
    {
        if (words == null || words.Count == 0)
        {
            _selectedWord = "Empty";
            return;
        }

        if (words.Count == 1)
        {
            _selectedWord = words[0];
            return;
        }

        int currentIndex = words.IndexOf(_selectedWord);
        int idx = Random.Range(0, words.Count - 1);

        if (idx >= currentIndex)
            idx++;

        _selectedWord = words[idx];
    }

}

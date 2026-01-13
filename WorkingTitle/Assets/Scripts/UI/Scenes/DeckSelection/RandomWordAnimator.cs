using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RandomWordAnimator : MonoBehaviour
{
    [Header("Core")]
    [SerializeField] private TMP_Text wordText;

    [Header("Spin Settings")]
    [Tooltip("Total time of the spin before landing on the final word")]
    [SerializeField] private float spinDuration = 10.0f;
    [Tooltip("How many intermediate words to show before the final one")]
    [SerializeField] private int   spinSteps    = 15;
    [Tooltip("Curve that eases from 0→1 but slows at the end")]
    [SerializeField] private AnimationCurve timeCurve = 
        AnimationCurve.EaseInOut(0, 0, 1, 1);

    private IReadOnlyList<string> _allWords;
    private string                _finalWord;

    private void Awake()
    {
        _allWords  = RandomWords.Instance.AllWords;
        _finalWord = RandomWords.Instance.GetRandomWord();
        wordText.text = "";
    }

    public void StartAnimation()
    {
        StartCoroutine(SpinCoroutine());
    }

    private IEnumerator SpinCoroutine()
    {
        // 1) Precompute absolute sample times (0 → spinDuration)
        float[] sampleTimes = new float[spinSteps + 1];
        for (int i = 0; i <= spinSteps; i++)
        {
            float t = (float)i / spinSteps;         // normalized [0..1]
            float eased = timeCurve.Evaluate(t);    // [0..1] but slow at end
            sampleTimes[i] = eased * spinDuration;  // map into [0..spinDuration]
        }

        // 2) Show each intermediate tick at its scheduled interval
        for (int i = 0; i < spinSteps; i++)
        {
            // Set a random filler word
            string w = _allWords[Random.Range(0, _allWords.Count)];
            wordText.text = $"{w}";

            // Wait the *difference* between this tick and the next
            float wait = sampleTimes[i + 1] - sampleTimes[i];
            yield return new WaitForSeconds(wait);
        }

        // 3) Finally show the real selected word
        wordText.text = $"{_finalWord}";
    }
}

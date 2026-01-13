using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class TutorialController : MonoBehaviour
{
    [Header("Slides (in order)")]
    [SerializeField] private List<GameObject> slides;

    [Header("Controls")]
    [SerializeField] private Button nextButton;
    public event Action OnTutorialComplete;

    private int currentIndex;

    void Awake()
    {
        nextButton.onClick.AddListener(AdvanceSlide);

        currentIndex = 0;
        for (int i = 0; i < slides.Count; i++)
            slides[i].SetActive(i == 0);
    }

    void AdvanceSlide()
    {
        slides[currentIndex].SetActive(false);
        currentIndex++;

        if (currentIndex < slides.Count)
        {
            slides[currentIndex].SetActive(true);
        }
        else
        {
            OnTutorialComplete?.Invoke();
            gameObject.SetActive(false);
        }
    }
}

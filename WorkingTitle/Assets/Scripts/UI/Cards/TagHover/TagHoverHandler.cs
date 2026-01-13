using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Image))]
public class TagHoverHandler : MonoBehaviour,
                              IPointerEnterHandler,
                              IPointerExitHandler
{
    [Header("References (assign in Inspector)")]
    [SerializeField] private Image   normalImage;
    [SerializeField] private Image   hoverImage;
    [SerializeField] private float   hoverDelay    = 0.2f;

    [Header("Tween Settings")]
    [SerializeField] private float   scaleDuration = 0.15f;
    [SerializeField] private float   hoverScale    = 1.4f;
    [SerializeField] private bool    fadeIn        = true;

    private Coroutine   _hoverCoroutine;
    private CanvasGroup _hoverCg;
    private Vector3     _baseScale;

    void Awake()
    {
        if (normalImage == null) Debug.LogError("normalImage missing on " + name);
        if (hoverImage  == null) Debug.LogError("hoverImage  missing on " + name);

        // hide hover right away
        hoverImage.gameObject.SetActive(false);
        _baseScale = hoverImage.transform.localScale;

        if (fadeIn)
        {
            _hoverCg = hoverImage.GetComponent<CanvasGroup>()
                   ?? hoverImage.gameObject.AddComponent<CanvasGroup>();
            _hoverCg.blocksRaycasts = false;
            _hoverCg.alpha = 0f;
        }
    }

    public void SetTag(string rawName)
    {
        // load normal
        var spr = Resources.Load<Sprite>($"AllTags/{rawName}");
        if (spr != null) normalImage.sprite = spr;

        // load hover
        spr = Resources.Load<Sprite>($"AllTagHovers/{rawName}");
        if (spr != null) hoverImage.sprite = spr;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        StopCoroutineIfNeeded();
        _hoverCoroutine = StartCoroutine(DelayedShow());
    }

    public void OnPointerExit(PointerEventData e)
    {
        StopCoroutineIfNeeded();
        if (hoverImage.gameObject.activeSelf)
            HideHover();
    }

    private IEnumerator DelayedShow()
    {
        yield return new WaitForSeconds(hoverDelay);
        ShowHover();
    }

    private void ShowHover()
    {
        // push hoverImage above the normal one
        hoverImage.transform.SetAsLastSibling();

        // show & reset
        hoverImage.gameObject.SetActive(true);
        hoverImage.transform.localScale = Vector3.zero;
        if (fadeIn) _hoverCg.alpha = 0f;

        // animate
        hoverImage.transform
                  .DOScale(_baseScale * hoverScale, scaleDuration)
                  .SetEase(Ease.OutBack);

        if (fadeIn)
            _hoverCg.DOFade(1f, scaleDuration).SetEase(Ease.OutQuad);
    }

    private void HideHover()
    {
        hoverImage.transform.DOKill();
        hoverImage.transform
                  .DOScale(_baseScale, scaleDuration)
                  .SetEase(Ease.InQuad)
                  .OnComplete(() =>
                  {
                      hoverImage.gameObject.SetActive(false);
                  });

        if (fadeIn)
            _hoverCg.DOFade(0f, scaleDuration);
    }

    private void StopCoroutineIfNeeded()
    {
        if (_hoverCoroutine != null)
            StopCoroutine(_hoverCoroutine);
    }
}

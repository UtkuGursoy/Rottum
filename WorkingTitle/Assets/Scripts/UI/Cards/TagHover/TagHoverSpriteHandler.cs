using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class TagHoverSpriteHandler : MonoBehaviour,
                                      IPointerEnterHandler,
                                      IPointerExitHandler
{
    [Header("References (assign in Inspector)")]
    [SerializeField] private SpriteRenderer normalRenderer;
    [SerializeField] private SpriteRenderer hoverRenderer;
    [SerializeField] private float hoverDelay    = 0.2f;

    [Header("Tween Settings")]
    [SerializeField] private float scaleDuration = 0.15f;
    [SerializeField] private float hoverScale    = 1.4f;
    [SerializeField] private bool  fadeIn        = true;

    private Coroutine _hoverCoroutine;
    private Vector3   _baseScale;
    private Color     _baseColor;

    void Awake()
    {
        if (normalRenderer == null) Debug.LogError("normalRenderer missing on " + name);
        if (hoverRenderer  == null) Debug.LogError("hoverRenderer  missing on " + name);

        hoverRenderer.gameObject.SetActive(false);
        _baseScale  = hoverRenderer.transform.localScale;
        _baseColor  = hoverRenderer.color;
        if (fadeIn)
        {
            var c = _baseColor;
            c.a = 0f;
            hoverRenderer.color = c;
        }
    }

    public void Initialize(SpriteRenderer normal, SpriteRenderer hover)
    {
        normalRenderer = normal;
        hoverRenderer  = hover;
    }

    public void SetTag(string rawName)
    {
        var spr = Resources.Load<Sprite>($"AllTags/{rawName}");
        if (spr != null) normalRenderer.sprite = spr;

        spr = Resources.Load<Sprite>($"AllTagHovers/{rawName}");
        if (spr != null) hoverRenderer.sprite = spr;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        StopCoroutineIfNeeded();
        _hoverCoroutine = StartCoroutine(DelayedShow());
    }

    public void OnPointerExit(PointerEventData e)
    {
        StopCoroutineIfNeeded();
        if (hoverRenderer.gameObject.activeSelf)
            HideHover();
    }

    private IEnumerator DelayedShow()
    {
        yield return new WaitForSeconds(hoverDelay);
        ShowHover();
    }

    private void ShowHover()
    {
        hoverRenderer.gameObject.SetActive(true);
        hoverRenderer.transform.localScale = Vector3.zero;
        if (fadeIn) hoverRenderer.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, 0f);

        hoverRenderer.transform
            .DOScale(_baseScale * hoverScale, scaleDuration)
            .SetEase(Ease.OutBack);

        if (fadeIn)
            hoverRenderer.DOFade(_baseColor.a, scaleDuration).SetEase(Ease.OutQuad);
    }

    private void HideHover()
    {
        hoverRenderer.transform.DOKill();
        hoverRenderer.transform
            .DOScale(_baseScale, scaleDuration)
            .SetEase(Ease.InQuad)
            .OnComplete(() => hoverRenderer.gameObject.SetActive(false));

        if (fadeIn)
            hoverRenderer.DOFade(0f, scaleDuration).SetEase(Ease.InQuad);
    }

    private void StopCoroutineIfNeeded()
    {
        if (_hoverCoroutine != null)
            StopCoroutine(_hoverCoroutine);
    }
}

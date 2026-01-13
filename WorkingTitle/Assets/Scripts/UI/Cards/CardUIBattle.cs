using UnityEngine;
using TMPro;
using Unity.Collections;
using UnityEngine.EventSystems;
using System;
using DG.Tweening;
using System.Collections;
using UnityEngine.Rendering; // Make sure you have this using statement for DOTween

public class CardUIBattle : CardUIObject, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    private BalleUIObject battleUIManager;
    private CanvasGroup canvasGroup;

    [Header("Art & Loading")]
    [SerializeField] private SpriteRenderer mainImg = null;  // assign in inspector

    [Header("Tags")]
    [SerializeField] private SpriteRenderer[] tagSlots = new SpriteRenderer[5];

    [Header("Hover Handlers")]
    [SerializeField] private TagHoverSpriteHandler[] tagHoverHandlers = new TagHoverSpriteHandler[5];

    [Header("Tag Numbers (Spell only)")]
    [SerializeField] private TMP_Text[] tagNumbers = new TMP_Text[5];

    [Header("Shield Options")]
    [SerializeField] private GameObject shieldObj = null;  // assign in inspector
    [SerializeField] private Sprite fullShieldSprite;         // Your full shield image
    [SerializeField] private Sprite damagedShieldSprite;      // Your damaged shield image

    [Header("Card‐type panels")]
    [SerializeField] private GameObject monsterCardInfo;
    [SerializeField] private GameObject spellCardInfo;

    private SortingGroup _sortingGroup;
    private int          _originalOrder;

    public bool IsBeingDragged { get; private set; } = false;

    private float initialZDepth;

    // NEW: Target rotation for the card when dragged
    private readonly Quaternion UP_ROTATION = Quaternion.Euler(0, 0, 0); // Or whatever 'upright' means for your card's visual design.
                                                                         // If your cards are 3D and face along Z, this might be Quaternion.identity.
                                                                         // If they need to be rotated on X to face the camera, adjust accordingly.
                                                                         // e.g., Quaternion.Euler(90, 0, 0) if they lay flat and need to stand up.
                                                                        
    private Vector3 _defaultArtScale;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        battleUIManager = BalleUIObject.Instance;
        if (battleUIManager == null)
        {
            Debug.LogError("CardUIObject: BalleUIObject Instance not found! Ensure it exists and its Awake method runs first.");
        }

        initialZDepth = transform.position.z;

        if (mainImg != null)
            _defaultArtScale = mainImg.transform.localScale;
            
        _sortingGroup = GetComponent<SortingGroup>();
        _sortingGroup.sortingLayerName = "Cards";
        _originalOrder =  _sortingGroup.sortingOrder;
    }


    public override void SetPigeonCard(ActionLogEntry entry, int imageID)
    {
        base.SetPigeonCard(entry, imageID);

        var sprite = Resources.Load<Sprite>($"cardArt/{imageID}");
        if (sprite != null && mainImg != null)
        {
            mainImg.sprite = sprite;
            mainImg.transform.localScale = _defaultArtScale;
        }
        else
        {
            Debug.LogWarning($"[CardUIBattle] Could not load art @ Resources/cardArt/{imageID}.png");
        }

    }

    public override void SetCardData(CardData data)
    {
        base.SetCardData(data);

        // Art
        var artSprite = Resources.Load<Sprite>($"cardArt/{data.imgID}");
        if (artSprite != null) 
        {
            mainImg.sprite = artSprite;
            mainImg.transform.localScale = _defaultArtScale;
        }
        else Debug.LogWarning($"[CardUIBattle] Could not load art @ Resources/cardArt/{data.imgID}.png");

        bool isMonster = data.cardType == CardBase.CardType.Monster;
        int count = isMonster
            ? Mathf.Clamp(data.monsterTagCount, 0, tagSlots.Length)
            : Mathf.Clamp(data.spellEffectCount, 0, tagSlots.Length);

        monsterCardInfo.SetActive(isMonster);
        spellCardInfo.SetActive(!isMonster);

        // Tags + hover
        for (int i = 0; i < tagSlots.Length; i++)
        {
            if (i < count)
            {
                string raw = isMonster
                    ? new[] { data.monsterTag0, data.monsterTag1, data.monsterTag2, data.monsterTag3, data.monsterTag4 }[i].ToString()
                    : new[] { data.spellEffect0, data.spellEffect1, data.spellEffect2, data.spellEffect3, data.spellEffect4 }[i].ToString();

                int us = raw.LastIndexOf('_');
                if (us >= 0 && int.TryParse(raw[(us + 1)..], out _))
                    raw = raw[..us];

                var spr = Resources.Load<Sprite>($"AllTags/{raw}");
                tagSlots[i].sprite = spr;
                tagSlots[i].gameObject.SetActive(spr != null);

                var hoverHandler = tagHoverHandlers[i];
                if (hoverHandler != null) hoverHandler.SetTag(raw);
            }
            else tagSlots[i].gameObject.SetActive(false);
        }

        // Spell numbers
        if (!isMonster)
        {
            int[] nums = { data.spellNumber0, data.spellNumber1, data.spellNumber2, data.spellNumber3, data.spellNumber4 };
            for (int i = 0; i < tagNumbers.Length; i++)
            {
                if (i < data.spellNumberCount)
                {
                    tagNumbers[i].text = nums[i].ToString();
                    tagNumbers[i].gameObject.SetActive(true);
                }
                else tagNumbers[i].gameObject.SetActive(false);
            }
        }
        else
        {
            for (int i = 0; i < tagNumbers.Length; i++)
                tagNumbers[i].gameObject.SetActive(false);
        }
    }


    public void SetShieldLevel(int level)
    {

        Transform shieldTransform = transform.Find("Shield");
        if (shieldTransform != null)
        {
            SpriteRenderer sr = shieldTransform.GetComponent<SpriteRenderer>();


            if (sr == null)
            {
                Debug.LogWarning("SetShieldLevel: No SpriteRenderer found on " + gameObject.name);
                return;
            }

            Vector3 scale = sr.transform.localScale;

            if (level <= 0)
            {
                // No shield: hide sprite and reset XY scale
                sr.sprite = null;
                return;
            }

            if (level == 2)
            {
                sr.sprite = fullShieldSprite;
                scale.z = -1f;
            }
            else if (level == 1)
            {
                sr.sprite = damagedShieldSprite;
                scale.z = -1f;
            }
            else
            {
                Debug.LogWarning($"Unknown shield level: {level} on {gameObject.name}");
                sr.sprite = null;
                scale.x = 1f;
                scale.y = 1f;
            }

            sr.transform.localScale = scale;
        }
        else
        {
            Debug.LogWarning("Shield GameObject not found in scene.");
        }
 
    }
    public void AnimateAttackChange(
    int amount,
    GameObject floatingTextPrefab,
    Camera uiCamera,
    Canvas mainCanvas
)
{
    if (mainCanvas == null || floatingTextPrefab == null || uiCamera == null)
    {
        Debug.LogWarning("AnimateAttackChange: Missing references!");
        return;
    }

    Vector3 worldPos = transform.position + Vector3.up * 1.5f;
    Vector3 screenPos = uiCamera.WorldToScreenPoint(worldPos);

    RectTransformUtility.ScreenPointToLocalPointInRectangle(
        mainCanvas.transform as RectTransform,
        screenPos,
        uiCamera,
        out Vector2 localPoint
    );

    // Optional: offset right for ATK
    localPoint += new Vector2(30f, 0f);

    GameObject floatingText = Instantiate(floatingTextPrefab, mainCanvas.transform);
    RectTransform rect = floatingText.GetComponent<RectTransform>();
    rect.anchoredPosition = localPoint;

    TMP_Text tmp = floatingText.GetComponent<TMP_Text>();
    tmp.text = $"+{amount}";
    tmp.color = new Color(1f, 1f, 0f); // orange-ish for rage

    StartCoroutine(FloatAndFadeText(rect, tmp));

    if (int.TryParse(AttackText.text, out int currentATK))
    {
        int newATK = currentATK + amount;
        AttackText.text = newATK.ToString();
        StartCoroutine(AnimateStatBounce(AttackText));
    }
    else
    {
        Debug.LogWarning("AnimateAttackChange: Could not parse current ATK text!");
    }
}

    public void AnimateHealthChange(
    int amount,
    GameObject floatingTextPrefab,
    Camera uiCamera,
    Canvas mainCanvas
)
    {
        if (mainCanvas == null || floatingTextPrefab == null || uiCamera == null)
        {
            Debug.LogWarning("AnimateHealthChange: Missing references!");
            return;
        }

        // 1️⃣ World to screen to canvas local point
        Vector3 worldPos = transform.position + Vector3.up * 1.5f;
        Vector3 screenPos = uiCamera.WorldToScreenPoint(worldPos);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform,
            screenPos,
            uiCamera,
            out Vector2 localPoint
        );

        // Optional: nudge left or right for flavor
        localPoint += new Vector2(-30f, 0f);

        // 2️⃣ Instantiate floating text
        GameObject floatingText = Instantiate(floatingTextPrefab, mainCanvas.transform);
        RectTransform rect = floatingText.GetComponent<RectTransform>();
        rect.anchoredPosition = localPoint;

        TMP_Text tmp = floatingText.GetComponent<TMP_Text>();
        tmp.text = amount > 0 ? $"+{amount}" : amount.ToString();
        tmp.color = amount < 0 ? Color.red : Color.green;

        StartCoroutine(FloatAndFadeText(rect, tmp));

        // 3️⃣ Actually update the HP stat
        if (int.TryParse(HealthText.text, out int currentHP))
        {
            int newHP = currentHP + amount; // Handles +/- correctly
            HealthText.text = newHP.ToString();
            StartCoroutine(AnimateStatBounce(HealthText));
        }
        else
        {
            Debug.LogWarning("AnimateHealthChange: Could not parse current HP text!");
        }
    }


    public void AnimateStatBuff(
        int buffAmount,
        TMP_Text statText,
        Vector3 worldOffset,
        Vector2 screenOffset,
        Color color,
        GameObject floatingTextPrefab,
        Camera uiCamera,
        Canvas mainCanvas
    )
    {
        if (mainCanvas == null || floatingTextPrefab == null || uiCamera == null || statText == null)
        {
            Debug.LogWarning("Missing required references for stat buff animation.");
            return;
        }

        // 1. Convert world position to screen position
        Vector3 worldPos = transform.position + worldOffset;
        Vector3 screenPos = uiCamera.WorldToScreenPoint(worldPos);

        // 2. Convert screen position to canvas space
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform,
            screenPos,
            uiCamera,
            out Vector2 localPoint
        );

        localPoint += screenOffset; // fine-tune placement (e.g., offset right or left)

        // 3. Instantiate floating text
        GameObject floatingText = Instantiate(floatingTextPrefab, mainCanvas.transform);
        RectTransform rect = floatingText.GetComponent<RectTransform>();
        rect.anchoredPosition = localPoint;

        TMP_Text tmp = floatingText.GetComponent<TMP_Text>();
        tmp.text = $"+{buffAmount}";
        tmp.alpha = 1f;
        tmp.color = color;

        StartCoroutine(FloatAndFadeText(rect, tmp));

        // 4. Update stat value visually
        if (int.TryParse(statText.text, out int currentValue))
        {
            int newValue = currentValue + buffAmount;
            statText.text = newValue.ToString();

            StartCoroutine(AnimateStatBounce(statText));
        }
    }

    private IEnumerator FloatAndFadeText(RectTransform rect, TMP_Text tmp)
    {
        Vector2 start = rect.anchoredPosition;
        Vector2 end = start + new Vector2(0, 60f); // Move up 60 UI units

        float duration = 1f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;

            rect.anchoredPosition = Vector2.Lerp(start, end, p);
            tmp.alpha = 1f - p;

            yield return null;
        }

        Destroy(rect.gameObject);
    }
    private IEnumerator AnimateStatBounce(TMP_Text text)
    {
        Vector3 originalScale = text.transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;

        float t = 0f;
        float duration = 10f;

        while (t < duration)
        {
            t += Time.deltaTime;
            text.transform.localScale = Vector3.Lerp(originalScale, targetScale, t / duration);
            yield return null;
        }

        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            text.transform.localScale = Vector3.Lerp(targetScale, originalScale, t / duration);
            yield return null;
        }

        text.transform.localScale = originalScale;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {


        if (battleUIManager == null) return;

        IsBeingDragged = true;

        canvasGroup.blocksRaycasts = false;

        _sortingGroup.sortingOrder = 32767;

        transform.DORotateQuaternion(UP_ROTATION, 0.1f) 
            .SetEase(Ease.OutQuad); 

        battleUIManager.OnCardDragStart(this);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (battleUIManager == null) return;

        Vector3 mouseScreenPosition = eventData.position;
        mouseScreenPosition.z = Camera.main.WorldToScreenPoint(transform.position).z;

        Vector3 newWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        transform.position = newWorldPosition;

        battleUIManager.OnCardDragging(this, newWorldPosition);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (battleUIManager == null) return;

        IsBeingDragged = false;
        canvasGroup.blocksRaycasts = true;

        _sortingGroup.sortingOrder = _originalOrder;

        battleUIManager.OnCardDragEnd(this);
    }


}
using System;
using System.Collections;
using System.IO;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class CardDataExtensions
{
    public static string GetMonsterTagEnumName(this CardData d, int i) => i switch {
        0 => d.monsterTag0.ToString(),
        1 => d.monsterTag1.ToString(),
        2 => d.monsterTag2.ToString(),
        3 => d.monsterTag3.ToString(),
        4 => d.monsterTag4.ToString(),
        _ => ""
    };

    public static string GetSpellEffectEnumName(this CardData d, int i) => i switch {
        0 => d.spellEffect0.ToString(),
        1 => d.spellEffect1.ToString(),
        2 => d.spellEffect2.ToString(),
        3 => d.spellEffect3.ToString(),
        4 => d.spellEffect4.ToString(),
        _ => ""
    };

    public static string StripSuffix(this string raw) {
        int us = raw.LastIndexOf('_');
        if (us >= 0 && int.TryParse(raw.Substring(us + 1), out _))
            return raw.Substring(0, us);
        return raw;
    }
}


public class CardUIDeckSelection : CardUIObject, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Art & Loading")]
    [SerializeField] private Image mainImage = null;
    [SerializeField] private GameObject spinner = null;

    [Header("Spinner Settings")]
    [SerializeField] private float spinSpeed = 180f;

    [Header("Tags")]
    [SerializeField] protected Image[] tagSlots = new Image[5];
    [SerializeField] protected TMP_Text[] tagNumbers = new TMP_Text[5]; // new field

    [Header("Hover Settings")]
    [Tooltip("Seconds to wait before starting the hover tween")]
    [SerializeField] private float hoverDelay = 0.05f;
    [Tooltip("How much larger the card gets when hovered, relative to base scale")]
    [SerializeField] private float hoverScaleFactor = 1.1f;
    [Tooltip("Tween duration")]
    [SerializeField] private float duration = 0.2f;

    [Header("Card‐type panels")]
    [SerializeField] private GameObject monsterCardInfo;
    [SerializeField] private GameObject spellCardInfo;

    private Coroutine _hoverCoroutine;
    // where we stash downloaded lambda art at runtime
    private string _lambdaFolder;
    // cache the PPU of your built-in sprites so runtime sprites match exactly
    private float _pixelsPerUnit;

    public void Awake()
    {
        ToggleOffSpinner();

        if (mainImage != null)
        {
            mainImage.preserveAspect = true;
            _pixelsPerUnit = mainImage.sprite?.pixelsPerUnit ?? 100f;
        }

        _lambdaFolder = Path.Combine(Application.temporaryCachePath, "cardArtLambda");
        Directory.CreateDirectory(_lambdaFolder);
    }

    public void ToggleOnSpinner()
    {
        if (mainImage) mainImage.enabled = false;
        if (spinner)
        {
            spinner.SetActive(true);
            spinner.transform.rotation = Quaternion.identity;
        }
    }

    public void ToggleOffSpinner()
    {
        if (mainImage) mainImage.enabled = true;
        if (spinner)
        {
            spinner.SetActive(false);
            spinner.transform.rotation = Quaternion.identity;
        }
    }

    public override void SetCardData(CardData data)
    {
        base.SetCardData(data);
        ToggleOffSpinner();

        // 1) Sprite art swap (unchanged)…
        var art = Resources.Load<Sprite>($"cardArt/{data.imgID}");
        if (mainImage != null && art != null)
            mainImage.sprite = art;
        else
            Debug.LogWarning($"Could not load art @ Resources/cardArt/{data.imgID}.png");

        // 2) Decide whether we're showing monster-tags or spell-effects
        bool isMonster = data.cardType == CardBase.CardType.Monster;
        int count = isMonster
                        ? Mathf.Clamp(data.monsterTagCount, 0, tagSlots.Length)
                        : Mathf.Clamp(data.spellEffectCount, 0, tagSlots.Length);

        monsterCardInfo.SetActive(isMonster);
        spellCardInfo.SetActive(!isMonster);


        for (int i = 0; i < tagSlots.Length; i++)
        {
            var slot = tagSlots[i];
            if (i < count)
            {
                // pick the right enum as a raw name
                string raw;
                if (isMonster)
                {
                    raw = i switch
                    {
                        0 => data.monsterTag0.ToString(),
                        1 => data.monsterTag1.ToString(),
                        2 => data.monsterTag2.ToString(),
                        3 => data.monsterTag3.ToString(),
                        4 => data.monsterTag4.ToString(),
                        _ => throw new ArgumentOutOfRangeException()
                    };
                }
                else
                {
                    raw = i switch
                    {
                        0 => data.spellEffect0.ToString(),
                        1 => data.spellEffect1.ToString(),
                        2 => data.spellEffect2.ToString(),
                        3 => data.spellEffect3.ToString(),
                        4 => data.spellEffect4.ToString(),
                        _ => throw new ArgumentOutOfRangeException()
                    };
                }

                // strip off any trailing “_number” suffix from the enum name
                int us = raw.LastIndexOf('_');
                if (us >= 0 && int.TryParse(raw.Substring(us + 1), out _))
                    raw = raw.Substring(0, us);

                // load from the unified AllTags folder:
                string path = $"AllTags/{raw}";
                Debug.Log($"[CardUIDeckSelection] Loading tag sprite from Resources/{path}.png");

                var spr = Resources.Load<Sprite>(path);
                if (spr != null)
                {
                    slot.sprite = spr;
                    slot.gameObject.SetActive(true);

                    // re‐use your existing hover loader:
                    var hoverHandler = slot.GetComponent<TagHoverHandler>();
                    if (hoverHandler != null)
                        hoverHandler.SetTag(raw);
                }
                else
                {
                    Debug.LogError($"[CardUIDeckSelection] Failed to load Resources/{path}.png");
                    slot.gameObject.SetActive(false);
                }
            }
            else
            {
                slot.gameObject.SetActive(false);
            }
        }

        if (!isMonster)
        {
            for (int i = 0; i < tagNumbers.Length; i++)
            {
                if (i < data.spellNumberCount)
                {
                    int num = i switch
                    {
                        0 => data.spellNumber0,
                        1 => data.spellNumber1,
                        2 => data.spellNumber2,
                        3 => data.spellNumber3,
                        4 => data.spellNumber4,
                        _ => 0
                    };
                    tagNumbers[i].text = num.ToString();
                    tagNumbers[i].gameObject.SetActive(true);
                }
                else
                {
                    tagNumbers[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            // monsters: hide all
            for (int i = 0; i < tagNumbers.Length; i++)
                tagNumbers[i].gameObject.SetActive(false);
        }

    }

    public void RefreshCard(CardData data)
    {
        bool isMonster = data.cardType == CardBase.CardType.Monster;
        monsterCardInfo.SetActive(isMonster);
        spellCardInfo.SetActive(!isMonster);

        AttackText.text = data.attack.ToString();
        HealthText.text = data.health.ToString();

        int count = isMonster
            ? Mathf.Clamp(data.monsterTagCount, 0, tagSlots.Length)
            : Mathf.Clamp(data.spellEffectCount, 0, tagSlots.Length);

        for (int i = 0; i < tagSlots.Length; i++)
        {
            var slot = tagSlots[i];
            if (i < count)
            {
                // extract raw enum name (as before)…
                string raw = isMonster
                    ? data.GetMonsterTagEnumName(i)
                    : data.GetSpellEffectEnumName(i);

                // strip suffix, load sprite, etc.
                raw = raw.StripSuffix();
                var spr = Resources.Load<Sprite>($"AllTags/{raw}");
                slot.sprite = spr;
                slot.gameObject.SetActive(spr != null);

                var hoverHandler = slot.GetComponent<TagHoverHandler>();
                if (hoverHandler != null)
                    hoverHandler.SetTag(raw);
            }
            else
            {
                slot.gameObject.SetActive(false);
            }
        }

        if (!isMonster)
        {
            for (int i = 0; i < tagNumbers.Length; i++)
            {
                if (i < data.spellNumberCount)
                {
                    int num = i switch
                    {
                        0 => data.spellNumber0,
                        1 => data.spellNumber1,
                        2 => data.spellNumber2,
                        3 => data.spellNumber3,
                        4 => data.spellNumber4,
                        _ => 0
                    };
                    tagNumbers[i].text = num.ToString();
                    tagNumbers[i].gameObject.SetActive(true);
                }
                else
                {
                    tagNumbers[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < tagNumbers.Length; i++)
                tagNumbers[i].gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Swap in a fresh image from disk.
    /// Call this once you know "cardArtLambda/{imgID}.png" exists.
    /// </summary>
    public void SwapImage(int imgID)
    {
        if (imgID <= 999)
        {
            // base art: sync load from Resources
            var art = Resources.Load<Sprite>($"cardArt/{imgID}");
            if (art != null)
                mainImage.sprite = art;
            else
                Debug.LogWarning($"SwapImage: no Resources sprite for ID {imgID}");
        }
        else
        {
            // lambda art: sync read from persistentDataPath
            var file = Path.Combine(_lambdaFolder, $"{imgID}.png");
            if (!File.Exists(file))
            {
                Debug.LogError($"SwapImage: file not found -> {file}");
                return;
            }

            var bytes = File.ReadAllBytes(file);
            var tex = new Texture2D(2, 2);
            if (tex.LoadImage(bytes))
            {
                var sprite = Sprite.Create(
                    tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.5f),
                    _pixelsPerUnit
                );
                mainImage.sprite = sprite;

                this.imgID = imgID;
                var playerDeck = PlayerManager.Instance.LocalHumanPlayer.PlayerState.deck;
                var index = DeckUtils.FindCardIndexInDeckByInstanceID(playerDeck, this.instanceID.ToString());
                var newcardData = playerDeck[index];
                newcardData.updateImageID(imgID);
                playerDeck[index] = newcardData;

            }
            else
            {
                Debug.LogError($"SwapImage: failed to decode PNG at {file}");
            }
        }
    }

    public void SaveLambdaArtToDisk(string newId, Texture2D tex)
    {
        if (tex == null)
        {
            Debug.LogError($"SaveLambdaArtToDisk: provided texture is null for ID {newId}");
            return;
        }
        try
        {
            byte[] png = tex.EncodeToPNG();
            string path = Path.Combine(_lambdaFolder, $"{newId}.png");
            File.WriteAllBytes(path, png);
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveLambdaArtToDisk: failed to write PNG for {newId}: {e}");
        }
    }

    void Update()
    {
        if (spinner != null && spinner.activeSelf)
            spinner.transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // kill any pending hide/show
        if (_hoverCoroutine != null) StopCoroutine(_hoverCoroutine);
        _hoverCoroutine = StartCoroutine(DelayedHover());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // cancel the pending hover if it hasn’t fired yet
        if (_hoverCoroutine != null)
        {
            StopCoroutine(_hoverCoroutine);
            _hoverCoroutine = null;
        }
        // immediately tween back to base scale
        transform.DOKill();
        transform.DOScale(GetScale(), duration)
                 .SetEase(Ease.OutQuad);
    }

    private IEnumerator DelayedHover()
    {
        yield return new WaitForSeconds(hoverDelay);

        // now do the hover tween
        transform.DOKill();
        transform.DOScale(GetScale() * hoverScaleFactor, duration)
                 .SetEase(Ease.OutQuad);

        _hoverCoroutine = null;
    }
    
    public void SetFromScriptable(MonsterCard m)
    {
        var data = new CardData
        {
            // basic fields
            cardName = m.cardName,
            instanceID = m.instanceID,
            cardType = m.cardType,
            imgID = m.imgID,

            // stats
            attack = m.attack,
            health = m.health,

            // tags
            monsterTagCount = Mathf.Min(m.tags.Count, 5),
            monsterTag0 = m.tags.Count > 0 ? m.tags[0] : MonsterCard.Tag.Normal,
            monsterTag1 = m.tags.Count > 1 ? m.tags[1] : MonsterCard.Tag.Normal,
            monsterTag2 = m.tags.Count > 2 ? m.tags[2] : MonsterCard.Tag.Normal,
            monsterTag3 = m.tags.Count > 3 ? m.tags[3] : MonsterCard.Tag.Normal,
            monsterTag4 = m.tags.Count > 4 ? m.tags[4] : MonsterCard.Tag.Normal,
        };

        SetCardData(data);
    }
    
    public void SetFromScriptable(SpellCard s)
    {
        var data = new CardData
        {
            // basic fields
            cardName = s.cardName,
            instanceID = s.instanceID,
            cardType = s.cardType,
            imgID = s.imgID,

            // spell text
            spellText = s.spellText,

            // effects
            spellEffectCount = Mathf.Min(s.spellEffectList.Count, 5),
            spellEffect0 = s.spellEffectList.Count > 0 ? s.spellEffectList[0] : SpellCard.SpellEffect.None,
            spellEffect1 = s.spellEffectList.Count > 1 ? s.spellEffectList[1] : SpellCard.SpellEffect.None,
            spellEffect2 = s.spellEffectList.Count > 2 ? s.spellEffectList[2] : SpellCard.SpellEffect.None,
            spellEffect3 = s.spellEffectList.Count > 3 ? s.spellEffectList[3] : SpellCard.SpellEffect.None,
            spellEffect4 = s.spellEffectList.Count > 4 ? s.spellEffectList[4] : SpellCard.SpellEffect.None,

            // numbers
            spellNumberCount = Mathf.Min(s.spellNumbers.Count, 5),
            spellNumber0 = s.spellNumbers.Count > 0 ? s.spellNumbers[0] : 0,
            spellNumber1 = s.spellNumbers.Count > 1 ? s.spellNumbers[1] : 0,
            spellNumber2 = s.spellNumbers.Count > 2 ? s.spellNumbers[2] : 0,
            spellNumber3 = s.spellNumbers.Count > 3 ? s.spellNumbers[3] : 0,
            spellNumber4 = s.spellNumbers.Count > 4 ? s.spellNumbers[4] : 0,
        };

        SetCardData(data);
    }
}

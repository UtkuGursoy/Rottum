using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class EffectButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References (drag in)")]
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image    _effectImage;
    [SerializeField] private Button   _button;
    [SerializeField] private Sprite   _defaultEffectSprite;

    private DeckEffect _effect;
    private string     _defaultDescription;
    private Vector3    _originalScale;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void Configure(DeckEffect effect, UnityAction onClicked)
    {
        _effect = effect;

        string desc = effect.GetDescription();
        if (effect.effectLabel == EffectLabel.BasicTagApply 
         || effect.effectLabel == EffectLabel.SelectedTagApply)
        {
            MonsterCard.Tag tag;
            if      (effect is GiveTagsEffect      gt) tag = gt.TagToApply;
            else if (effect is GiveSelectedTagsEffect gst) tag = gst.TagToApply;
            else                                         tag = default;

            var rawTag = tag.ToString();
            desc = desc.Replace(rawTag, $"<b>{rawTag}</b>");
        }

        _defaultDescription       = desc;
        _descriptionText.richText = true;
        _descriptionText.text     = desc;

        Sprite spriteToShow = _defaultEffectSprite;
        if (effect.effectLabel == EffectLabel.BasicTagApply
         || effect.effectLabel == EffectLabel.SelectedTagApply)
        {
            var rawTag = effect.EffectID.Split('_')[^1];
            var tagSpr = Resources.Load<Sprite>($"AllTags/{rawTag}");
            if (tagSpr != null) spriteToShow = tagSpr;
        }
        else if (effect is BoostMonstersEffect bm)
        {
            spriteToShow = LoadBoostSprite(bm.AtkBoost, bm.HealthBoost);
        }
        else if (effect is BoostSelectedMonstersEffect bs)
        {
            spriteToShow = LoadBoostSprite(bs.AtkBoost, bs.HealthBoost);
        }

        _effectImage.sprite = spriteToShow;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(onClicked);

        SetupImageHover();
    }

    private Sprite LoadBoostSprite(int atk, int hp)
    {
        string name = atk > 0 && hp > 0
            ? "plus_plus"
            : atk < 0 && hp < 0
                ? "minus_minus"
                : "plus_minus";

        var s = Resources.Load<Sprite>($"EffectImages/{name}");
        return s ?? _defaultEffectSprite;
    }

    private void SetupImageHover()
    {
        var trigger = _effectImage.GetComponent<EventTrigger>()
                     ?? _effectImage.gameObject.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEntry.callback = new EventTrigger.TriggerEvent();
        enterEntry.callback.AddListener((_) => OnImageHoverEnter());
        trigger.triggers.Add(enterEntry);

        var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback = new EventTrigger.TriggerEvent();
        exitEntry.callback.AddListener((_) => OnImageHoverExit());
        trigger.triggers.Add(exitEntry);

        var clickEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        clickEntry.callback = new EventTrigger.TriggerEvent();
        clickEntry.callback.AddListener((_) => _button.onClick.Invoke());
        trigger.triggers.Add(clickEntry);
    }

    private void OnImageHoverEnter()
    {
        if (_effect.effectLabel == EffectLabel.BasicTagApply
         || _effect.effectLabel == EffectLabel.SelectedTagApply)
        {
            MonsterCard.Tag tag;
            if      (_effect is GiveTagsEffect      gt) tag = gt.TagToApply;
            else if (_effect is GiveSelectedTagsEffect gst) tag = gst.TagToApply;
            else                                        return;

            var desc = MonsterTagDescriptions
                       .Descriptions[tag]
                       .UserFacingDescription;
            _descriptionText.text = $"{tag}: {desc}";
        }
    }

    private void OnImageHoverExit()
    {
        _descriptionText.text = _defaultDescription;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_originalScale * 1.1f, 0.5f).SetEase(Ease.OutQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_originalScale, 0.5f).SetEase(Ease.OutQuad);
    }

    public DeckEffect Effect => _effect;
}

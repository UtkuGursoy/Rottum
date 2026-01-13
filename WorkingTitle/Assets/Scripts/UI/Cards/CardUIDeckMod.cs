using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections.Generic;

[RequireComponent(typeof(CardUIDeckSelection))]
public class CardUIDeckMod : CardUIDeckSelection, IPointerClickHandler
{
    [Header("Selection Tint")]
    [SerializeField] private Image _backgroundToTint;
    [SerializeField] private Color _selectedColor = new Color(1f, 0.84f, 0f, 0.5f);

    private Color    _originalColor;
    private bool     _isSelected;
    private CardData _originalData;    // <-- store this
    private CardData _workingData;     // <-- clone for visuals

    private new void Awake()
    {
        base.Awake();
        if (_backgroundToTint != null)
            _originalColor = _backgroundToTint.color;
    }

    public override void SetCardData(CardData data)
    {
        // first time we see this card, cache the original
        if (_originalData.instanceID.Length == 0)
            _originalData = data;

        // work on a fresh copy for UI mutations
        _workingData = data;

        base.SetCardData(_workingData);
    }

    public void OnPointerClick(PointerEventData eventData)
        => DeckModificationController.instance.OnCardClicked(gameObject);

    public void SetSelected(bool selected)
    {
        if (_isSelected == selected || _backgroundToTint == null) return;
        _isSelected = selected;
        _backgroundToTint.color = selected ? _selectedColor : _originalColor;
    }

    public void ApplyEffectVisual(DeckEffect effect)
    {
        if (effect is BoostSelectedMonstersEffect boost)
        {
            _workingData.attack += boost.AtkBoost;
            _workingData.health += boost.HealthBoost;
            RefreshCard(_workingData);
        }
        else if (effect is GiveSelectedTagsEffect tagEff)
        {
            string raw = tagEff.TagToApply.ToString().StripSuffix();
            var spr = Resources.Load<Sprite>($"AllTags/{raw}");
            if (spr != null)
            {
                for (int i = 0; i < tagSlots.Length; i++)
                {
                    if (!tagSlots[i].gameObject.activeSelf)
                    {
                        tagSlots[i].sprite = spr;
                        tagSlots[i].gameObject.SetActive(true);
                        var hover = tagSlots[i].GetComponent<TagHoverHandler>();
                        if (hover != null) hover.SetTag(raw);
                        break;
                    }
                }
            }
        }
    }


    public void UnapplyEffectVisual()
    {
        // restore the UI from the original data
        SetCardData(_originalData);
        // restore selection tint if still selected
        _backgroundToTint.color = _isSelected ? _selectedColor : _originalColor;
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

[RequireComponent(typeof(Button))]
public class EffectPanel : MonoBehaviour
{
    [Header("UI References (drag in)")]
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private Image    _effectImage;
    [SerializeField] private Button   _button;
    [SerializeField] private Sprite   _defaultEffectSprite;

    private DeckEffect _effect;

    public void Configure(DeckEffect effect, UnityAction onClicked)
    {
        _effect = effect;
        _descriptionText.text = effect.GetDescription();

        Sprite spriteToShow = _defaultEffectSprite;

        if (effect.effectLabel == EffectLabel.BasicTagApply
         || effect.effectLabel == EffectLabel.SelectedTagApply)
        {
            var parts = effect.EffectID.Split('_');
            var rawTag = parts[parts.Length - 1];
            var tagSprite = Resources.Load<Sprite>($"AllTags/{rawTag}");
            if (tagSprite != null)
                spriteToShow = tagSprite;
        }

        _effectImage.sprite = spriteToShow;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(onClicked);
    }

    public DeckEffect Effect => _effect;
}

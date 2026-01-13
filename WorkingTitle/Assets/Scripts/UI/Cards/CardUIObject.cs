using UnityEngine;
using TMPro;
using Unity.Collections;
using System.Collections;

public class CardUIObject : MonoBehaviour
{
    public FixedString64Bytes instanceID;
    public int imgID;
    public CardEditability editability;
    public CardBase.CardType cardType; 
    [SerializeField] private TMP_Text nameText = null;
    [SerializeField] private TMP_Text attackText = null;
    [SerializeField] private TMP_Text healthText = null;
    [SerializeField] private TMP_Text spellDescription = null;
    private float scale = 1.0f;

    public TMP_Text AttackText => attackText;
    public TMP_Text HealthText => healthText;
    public TMP_Text SpellText => spellDescription;

    public virtual void SetCardData(CardData data)
    {
        instanceID      = data.instanceID;
        nameText.text   = data.cardName.ToString();
        attackText.text = data.attack.ToString();
        healthText.text = data.health.ToString();
        editability     = data.editability;
        cardType        = data.cardType;
        imgID           = data.imgID;

        if (spellDescription != null)
        {
            // for monsters we always show “Empty”; otherwise fall back to whatever text—or blank
            spellDescription.text = data.cardType == CardBase.CardType.Monster
                ? "Empty"
                : (data.spellText.ToString() ?? "");
        }
    }

    public virtual void SetPigeonCard(ActionLogEntry entry, int imageID)
    {
        instanceID = entry.sourceCardID;
        nameText.text = "Pigeon";
        attackText.text = entry.sourceATKAfter.ToString();
        healthText.text = entry.sourceHPAfter.ToString();
        editability = 0;
        cardType = 0;
        imgID = imageID;
    }

    public void ApplyScale(float newScale)
    {
        scale = newScale;
        transform.localScale = Vector3.one * scale;
    }
    public float GetScale() => scale;


    


}
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class SharedDamageSlider : MonoBehaviour
{
    [Header("References")]
    public Slider damageSlider;

    [Header("Damage Settings")]
    public float totalDamage = 0f;
    public float playerDamage = 0f;
    [SerializeField] private TMP_Text battleNumber = null;

    public void UpdateDamage(int playerID, float amount)
    {
        if (playerID == 1)
            playerDamage += amount;
        totalDamage += amount;
        damageSlider.value = totalDamage > 0 ? playerDamage / totalDamage : 0.5f;

        var opponentDamage = totalDamage - playerDamage;

        var dmg = opponentDamage > playerDamage ? opponentDamage : playerDamage;
        battleNumber.text = $"{dmg}";
        battleNumber.color = opponentDamage > playerDamage ? Color.red :  Color.blue;
    }

    public void ResetBar()
    {
        totalDamage = 0f;
        playerDamage = 0f;
        damageSlider.value = 0.5f;
        battleNumber.text = $"{0}";
        battleNumber.color =  Color.blue;
    }

}

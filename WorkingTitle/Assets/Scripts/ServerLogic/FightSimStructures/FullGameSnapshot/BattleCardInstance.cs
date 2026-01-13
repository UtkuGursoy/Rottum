using System;
using System.Collections.Generic;
using System.Net.Mail;

public struct DamageResult
{
    public int AppliedDamage;      // The damage after shield is considered
    public bool ShieldUsed;        // Whether a shield was used
    public bool ShieldDepleted;    // Whether shieldLeft went from >0 to 0
}

// A battle card instance for simulation with extra temporary fields
public class BattleCardInstance
{
    public CardData cardData;

    // Temporary battle state, not sent over network

    public int spellImprovement = 0;
    public int attacksLeft = 2;
    private int maxAttacks = 2;
    public int damageTakenThisTurn = 0;

    private int originalHealth = -10;

    private int originalAttack = -10;

    public int shieldLeft = 0;


    public void SetOriginal(int health, int attack)
    {
        originalHealth = health;
        originalAttack = attack;
    }

    public void resetStats()
    {
        cardData.attack = originalAttack;
        cardData.health = originalHealth;
        attacksLeft = maxAttacks;
    }

    public BattleCardInstance(CardData cardData)
    {
        this.cardData = cardData;
        SetOriginal(cardData.health, cardData.attack);
    }


}

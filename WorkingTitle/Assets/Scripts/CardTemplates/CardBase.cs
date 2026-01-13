using UnityEngine;
using System.Collections.Generic;




public abstract class CardBase : ScriptableObject {
    public string cardName;
    public string instanceID;
    public CardClass cardClass;
    public CardType cardType;

    public CardSet set;

    public int imgID;

    public enum CardSet
    {
        Base,
        RandomPool,
    }

    public enum CardType
    {
        Monster,
        Spell,
        TokenMonster,

    }

    public enum CardClass
    {
        RockandRoll,
        Wizard,
        Rogue,
        Paladin,
        Trash,
        Zoologist,
        Chef,
        Botanist,
        Neutral,
        TestClass
    }

}
using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "New Spell Card", menuName = "Card/Spell")]


public class SpellCard : CardBase{
    public string spellText;
    public List<SpellEffect> spellEffectList;
    public List<int> spellNumbers;

    public enum SpellEffect
    {
        ///  Targeted Damage
        Deal_Damage,
        Deal_Damage_To_Monster,
        Deal_Damage_To_Lowest_Opponent_Health_Monster,

        Deal_Damage_To_Highest_Opponent_Health_Monster,

        Deal_Damage_To_Highest_Opponent_Attack_Monster,

        Deal_Damage_To_Lowest_Opponent_Attack_Monster,

        // Player Health Modification

        Deal_Damage_To_Opponent,
        Deal_Damage_To_Self,

        // Card Draw
        Increase_Draws_Player,
        Increase_Draws_Opponent,
        Decrease_Draws_Player,
        Decrease_Draws_Opponent,

        // Mass Stat Modification

        Deal_Damage_To_All_Opponent_Monsters,
        Deal_Damage_To_All_Monsters,
        Deal_Damage_To_Lane,
        Deal_Damage_To_Opponent_Lane,
        Increase_Health_All,
        Increase_Health_Player,
        Decrease_Attack_All,
        Decrease_Attack_Opponent,
        Decrease_Attack_Player,
        Increase_Attack_Player,
        Deal_Damage_To_Own_Monsters,

        

        // Attack Lock
        Less_Attacks_Lane_Opponent,
        Less_Attacks_ALL,
        Less_Attacks_Opponent,
        More_Attacks_Opponent,
        More_Attacks_Player,



        None
    }
}
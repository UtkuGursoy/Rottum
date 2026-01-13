using System;
using UnityEngine;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

public struct DealDamageResult
{
    // Attacker
    public int sourceHPBefore;
    public int sourceHPAfter;
    public bool sourceDied;

    // Defender
    public int targetHPBefore;
    public int targetHPAfter;
    public int AppliedDamage;
    public bool ShieldUsed;
    public bool ShieldDepleted;
    public bool targetDied;

    // Other
    public string message;
}

public static class SnapshotUtils
{
    public static readonly System.Random rng = new System.Random();
    public static bool IsValidMonster(BattleCardInstance card)
    {
        return card != null &&
               (card.cardData.cardType == CardBase.CardType.Monster ||
                card.cardData.cardType == CardBase.CardType.TokenMonster);
    }


    public static ulong GetOpponentId(ulong playerId, GameSnapshot snapshot)
    {
        foreach (var id in snapshot.playerSnapshots.Keys)
        {
            if (id != playerId)
                return id;
        }
        throw new System.Exception("Opponent player not found");
    }

    public static void sendToGrave(BattleCardInstance card, GameSnapshot snapshot)
    {
        if (FindCardLocation(card.cardData.instanceID, snapshot, out ulong playerId, out int laneIndex, out int zoneIndex))
        {
            var playerSnap = snapshot.playerSnapshots[playerId];
            var lane = playerSnap.board.GetLane(laneIndex);

            lane.SetZone(zoneIndex, null);  // Remove card from lane

            if (card.cardData.cardType==CardBase.CardType.TokenMonster){ return; } // Tokens don't go to grave
            playerSnap.grave.Add(card);  // Add to graveyard
        }
    }

    public static bool VerifyDeath(BattleCardInstance card, GameSnapshot snapshot)
    {
        /// For a singular death check
        if (card.cardData.health <= 0)
        {
            if (!SnapshotUtils.FindCardLocation(card.cardData.instanceID, snapshot, out ulong playerId, out _, out _))
            {
                ///Card not on the board
                return false;
            }
            ;

            /// Death Logic
            card.resetStats();

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.Death,
                sourceCardID = card.cardData.instanceID,
                message = $"{card.cardData.cardName} has died"
            });

            // Apply death effects
            if (card.cardData.cardType == CardBase.CardType.Monster)
            {
                MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
                    otherCard: null,                         // No opposing card relevant
                    tagCard: card,                           // The card with the tag
                    damageTaken: 0,                          // No damage; triggered by death event
                    playerId: playerId,                      // Owner of the card
                    snapshot: snapshot,
                    timing: TagActivationTiming.OnDeath,
                    actionType: ActionType.Death
                    );
            }

            sendToGrave(card, snapshot);

            /// Monster did die
            return true;
            
        }
        else
        {

            ///Monster Survived
            return false;
        }
    }



    public static bool FindCardLocation(FixedString64Bytes cardinstanceID, GameSnapshot snapshot, out ulong playerId, out int laneIndex, out int zoneIndex)
    {
        foreach (var kvp in snapshot.playerSnapshots)
        {
            playerId = kvp.Key;
            var playerSnap = kvp.Value;

            for (int lane = 0; lane < playerSnap.board.LaneCount(); lane++)
            {
                var laneObj = playerSnap.board.GetLane(lane);
                for (int zone = 0; zone < laneObj.ZoneCount(); zone++)
                {
                    var zoneCard = laneObj.GetZone(zone);
                    if (zoneCard != null && zoneCard.cardData.instanceID.Equals(cardinstanceID))
                    {
                        zoneIndex = zone;
                        laneIndex = lane;
                        return true;
                    }
                }
            }
        }

        playerId = 0;
        laneIndex = -1;
        zoneIndex = -1;
        return false;
    }

    public static BattleCardInstance FindFirstValidMonsterInLaneExcluding(LaneBattleState lane, int excludeZoneIndex)
    {
        for (int i = 0; i < lane.ZoneCount(); i++)
        {
            if (i == excludeZoneIndex) continue;

            var card = lane.GetZone(i);
            if (IsValidMonster(card))
                return card;
        }
        return null;
    }

    public static void Deal_Damage_To_Monster(
    BattleCardInstance victim,
    BattleCardInstance damage_source,
    int damageAmount,
    ulong damage_sourcePlayerId,
    ulong victimPlayerId,
    ActionType actionType,
    string messageTemplate,
    GameSnapshot snapshot,
    bool suppressLogging = false)
    {

        /// Apply Tags for Defender (The Victim)
        (bool defenderdamageCancelled, int defendernewDamageAmount) = MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
            damage_source,
            victim,
            damageAmount,
            victimPlayerId,
            snapshot,
            TagActivationTiming.OnDamageCalculationDefender,
            actionType);

        if (defenderdamageCancelled || VerifyDeath(victim, snapshot))
        {
            // Damage was cancelled (e.g. evaded,shielded), or attacker is dead
            return;
        }

        /// Apply Tags for Attacker (damage_source)
        (bool attackerdamageCancelled, int attackernewDamageAmount) = MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
            victim,
            damage_source,
            defendernewDamageAmount,
            victimPlayerId,
            snapshot,
            TagActivationTiming.OnDamageCalculationAttacker,
            actionType);

        if (attackerdamageCancelled || VerifyDeath(victim, snapshot))
        {
            // Damage was cancelled (e.g. evaded,shielded), or attacker is dead
            return;
        }

        /// Apply the damage
        var victimData = victim.cardData;
        int victimHPBefore = victimData.health;
        victimData.health -= attackernewDamageAmount;
        victim.cardData = victimData;

        int victimHPAfter = Math.Max(0, victimData.health);

        if (!suppressLogging)
        {
            string message = messageTemplate
             .Replace("{damage}", damageAmount.ToString())
             .Replace("{targetMonster}", victimData.cardName.Value);

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = actionType,
                sourcePlayerID = damage_sourcePlayerId,
                targetPlayerID = victimPlayerId,
                sourceCardID = damage_source.cardData.instanceID,
                targetCardID = victim.cardData.instanceID,
                targetHPBefore = victimHPBefore,
                targetHPAfter = victimHPAfter,
                message = message
            });

        }


        if (!(actionType == ActionType.MonsterAttackedMonsterResult))
        {
            if (!VerifyDeath(victim, snapshot))
            {
                /// Survived Damage Logic
                MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
                damage_source,
                victim,
                damageAmount,
                victimPlayerId,
                snapshot,
                TagActivationTiming.OnDamageSurvived,
                actionType
                );

            }


        }


    }


    public static void Deal_DirectDamageToPlayer(
    int damageAmount,
    BattleCardInstance sourceCard,
    ulong targetPlayerId,
    ActionType actionType,
    string messageTemplate,
    GameSnapshot snapshot)
    {
        /// Deals damage to an opponent directly from a source card
        var targetPlayerSnap = snapshot.playerSnapshots[targetPlayerId];
        int hpBefore = targetPlayerSnap.damageTaken;
        targetPlayerSnap.damageTaken += damageAmount;

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = actionType,
            sourceCardID = sourceCard.cardData.instanceID,
            targetPlayerID = targetPlayerId,
            targetHPBefore = hpBefore,
            value = damageAmount,
            targetHPAfter = targetPlayerSnap.damageTaken,
            message = messageTemplate
                .Replace("{damage}", damageAmount.ToString())
                .Replace("{targetPlayer}", targetPlayerId.ToString())
        });
    }

    public static void Heal_Player(
        ulong healedPlayerID,
        BattleCardInstance healingCard,
        int value,
        GameSnapshot snapshot)
    {

        var targetPlayerSnap = snapshot.playerSnapshots[healedPlayerID];
        int hpBefore = targetPlayerSnap.damageTaken;
        targetPlayerSnap.damageTaken = Mathf.Max(0, hpBefore - value);

        /// If the heal did something, log it
        if (!(hpBefore == targetPlayerSnap.damageTaken))
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.PlayerHealed,
                sourceCardID = healingCard.cardData.instanceID,
                targetPlayerID = healedPlayerID,
                targetHPBefore = hpBefore,
                targetHPAfter = targetPlayerSnap.damageTaken,
                message = $"{healingCard.cardData.cardName} healed {healedPlayerID} from {hpBefore} to {targetPlayerSnap.damageTaken}"
            });
        }

    }





    public static int GetSpellNumberFromIndex(BattleCardInstance card, int index,bool ignoreBuffs = false)
    {
        var cardData = card.cardData;
        int spellBuff = card.spellImprovement;

        if (cardData == null)
        {
            Debug.LogError("cardData is null!");
            throw new ArgumentNullException(nameof(cardData));
        }

        int result = index switch
        {
            0 => cardData.spellNumber0,
            1 => cardData.spellNumber1,
            2 => cardData.spellNumber2,
            3 => cardData.spellNumber3,
            4 => cardData.spellNumber4,
            _ => -1 // fallback for now
        };

        if (result == -1)
        {
            Debug.LogError($"Invalid spell number index: {index}. cardData spells: [0: {cardData.spellNumber0}, 1: {cardData.spellNumber1}, 2: {cardData.spellNumber2}, 3: {cardData.spellNumber3}, 4: {cardData.spellNumber4}]");
            Debug.Log(cardData);
            throw new ArgumentOutOfRangeException(nameof(index), $"Invalid spell number index: {index}");
        }
        
        if (ignoreBuffs) { return result; }

        return result + spellBuff;
    }
    

    public static BattleCardInstance CreateToken(string name, int atk, int health)
    {
        // Create or fetch your pigeon card template here
        var tokenCard = new CardData
        {
            instanceID = new Unity.Collections.FixedString64Bytes(Guid.NewGuid().ToString()),
            cardName = new Unity.Collections.FixedString64Bytes(name),
            cardType = CardBase.CardType.TokenMonster,
            cardClass = CardBase.CardClass.Neutral,
            attack = atk,
            health = health,
            original_attack = atk,
            original_health = health,
            monsterTagCount = 0
        };

        return new BattleCardInstance(tokenCard);

    }
}

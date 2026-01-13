using UnityEngine;
using System.Collections;
using Unity.Netcode;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor.ShaderKeywordFilter;
#endif
public static class FightLogic
{
    public static void GenerateOutcome(GameSnapshot snapshot)
    {
        Debug.LogWarning("PreCombatBelow");
        SnapshotPrinter.PrintSnapshot(snapshot);
        /// Three Phases
        ApplyAllTagEffects(snapshot, TagActivationTiming.BeforeCombat);
        applySpells(snapshot, TagActivationTiming.Spell);
        applyCombat(snapshot, TagActivationTiming.Combat);
        ///ApplyAllTagEffects(snapshot, TagActivationTiming.AfterCombat);
        Debug.LogWarning("PostCombatBelow");
        SnapshotPrinter.PrintSnapshot(snapshot);

    }

    private static void ApplyAllTagEffects(GameSnapshot snapshot, TagActivationTiming timing)
    {
        // Get the player IDs (assuming exactly 2 players)
        var playerIds = snapshot.playerSnapshots.Keys.ToList();
        if (playerIds.Count != 2)
            throw new Exception("Expected exactly 2 players");

        var rnd = new System.Random();

        for (int laneIndex = 0; laneIndex < snapshot.playerSnapshots[playerIds[0]].board.LaneCount(); laneIndex++)
        {
            for (int zoneIndex = 0; zoneIndex < snapshot.playerSnapshots[playerIds[0]].board.GetLane(laneIndex).ZoneCount(); zoneIndex++)
            {
                // Pick random order between the two players
                var order = rnd.Next(2) == 0
                    ? new[] { playerIds[0], playerIds[1] }
                    : new[] { playerIds[1], playerIds[0] };

                foreach (var playerId in order)
                {
                    var playerSnap = snapshot.playerSnapshots[playerId];
                    var lane = playerSnap.board.GetLane(laneIndex);
                    var zoneCard = lane.GetZone(zoneIndex);
                    if (zoneCard == null) continue;

                    var cardData = zoneCard.cardData;
                    foreach (var tag in cardData.GetMonsterTags())
                    {
                        if (MonsterTagEffectRegistry.TryGetEffect(tag, out var effect) && (effect.ActivationTiming == timing || effect.ActivationTiming == TagActivationTiming.MultipleTimings))
                        {
                            var location = new CardLocation()
                            {
                                PlayerId = playerId,
                                LaneIndex = laneIndex,
                                ZoneIndex = zoneIndex,
                                TagCard = zoneCard
                            };

                            effect.ApplyEffect(location, snapshot);
                        }
                    }
                }
            }
        }

    }
    private static void applySpells(GameSnapshot snapshot, TagActivationTiming timing)
    {
        var playerIds = new List<ulong>(snapshot.playerSnapshots.Keys);
        if (playerIds.Count < 2) return; // Optional safety check

        var p1Id = playerIds[0];
        var p2Id = playerIds[1];

        int laneCount = snapshot.playerSnapshots[p1Id].board.LaneCount();
        int zoneCount = snapshot.playerSnapshots[p1Id].board.GetLane(0).ZoneCount();

        for (int laneIndex = 0; laneIndex < laneCount; laneIndex++)
        {
            for (int zoneIndex = 0; zoneIndex < zoneCount; zoneIndex++)
            {
                var p1Snap = snapshot.playerSnapshots[p1Id];
                var p2Snap = snapshot.playerSnapshots[p2Id];

                var p1Card = p1Snap.board.GetLane(laneIndex).GetZone(zoneIndex);
                var p2Card = p2Snap.board.GetLane(laneIndex).GetZone(zoneIndex);

                if (p1Card == null && p2Card == null) continue;

                bool p1IsSpell = p1Card?.cardData.cardType == CardBase.CardType.Spell;
                bool p2IsSpell = p2Card?.cardData.cardType == CardBase.CardType.Spell;

                if (p1IsSpell && p2IsSpell)
                {
                    // Randomly choose the order between the two spells
                    var spells = new[] { (playerId: p1Id, card: p1Card), (playerId: p2Id, card: p2Card) };
                    if (UnityEngine.Random.value < 0.5f)
                    {
                        var temp = spells[0];
                        spells[0] = spells[1];
                        spells[1] = temp;
                    }

                    foreach (var (playerId, card) in spells)
                    {
                        SpellEffectRegistry.TryApplySpellEffect(playerId, laneIndex, zoneIndex, card, snapshot, timing);
                    }
                    continue;
                }

                SpellEffectRegistry.TryApplySpellEffect(p1Id, laneIndex, zoneIndex, p1Card, snapshot, timing);
                SpellEffectRegistry.TryApplySpellEffect(p2Id, laneIndex, zoneIndex, p2Card, snapshot, timing);
            }
        }

    }

    private static void applyCombat(GameSnapshot snapshot, TagActivationTiming timing)
    {
        var playerIds = new List<ulong>(snapshot.playerSnapshots.Keys);
        ulong p1Id = playerIds[0];
        ulong p2Id = playerIds[1];

        var p1Snap = snapshot.playerSnapshots[p1Id];
        var p2Snap = snapshot.playerSnapshots[p2Id];

        int laneCount = p1Snap.board.LaneCount();
        int zoneCount = p1Snap.board.GetLane(0).ZoneCount();

        bool combatOccurred = true;

        while (combatOccurred)
        {
            combatOccurred = false;

            for (int laneIndex = 0; laneIndex < laneCount; laneIndex++)
            {
                for (int zoneIndex = 0; zoneIndex < zoneCount; zoneIndex++)
                {
                    var p1Card = p1Snap.board.GetLane(laneIndex).GetZone(zoneIndex);
                    var p2Card = p2Snap.board.GetLane(laneIndex).GetZone(zoneIndex);

                    bool p1CanAttack = SnapshotUtils.IsValidMonster(p1Card) && p1Card.attacksLeft > 0;
                    bool p2CanAttack = SnapshotUtils.IsValidMonster(p2Card) && p2Card.attacksLeft > 0;

                    /// Randomly pick the attack order
                    if (p1CanAttack && p2CanAttack)
                    {
                        bool p1GoesFirst = UnityEngine.Random.value < 0.5f;

                        if (p1GoesFirst)
                        {
                            combatOccurred |= ResolveAttack(p1Card, p1Id, laneIndex, zoneIndex, snapshot, p2Id);

                            // Refresh state after potential combat
                            p2Card = p2Snap.board.GetLane(laneIndex).GetZone(zoneIndex);
                            if (SnapshotUtils.IsValidMonster(p2Card) && p2Card.attacksLeft > 0)
                                combatOccurred |= ResolveAttack(p2Card, p2Id, laneIndex, zoneIndex, snapshot, p1Id);
                        }
                        else
                        {
                            combatOccurred |= ResolveAttack(p2Card, p2Id, laneIndex, zoneIndex, snapshot, p1Id);
                            p1Card = p1Snap.board.GetLane(laneIndex).GetZone(zoneIndex);
                            if (SnapshotUtils.IsValidMonster(p1Card) && p1Card.attacksLeft > 0)
                                combatOccurred |= ResolveAttack(p1Card, p1Id, laneIndex, zoneIndex, snapshot, p2Id);
                        }
                    }
                    else if (p1CanAttack)
                    {
                        combatOccurred |= ResolveAttack(p1Card, p1Id, laneIndex, zoneIndex, snapshot, p2Id);
                    }
                    else if (p2CanAttack)
                    {
                        combatOccurred |= ResolveAttack(p2Card, p2Id, laneIndex, zoneIndex, snapshot, p1Id);
                    }
                }
            }
            ApplyAllTagEffects(snapshot, TagActivationTiming.AfterCombat);
        }
    }

    private static bool ResolveAttack(
        BattleCardInstance attacker,
        ulong attackerId,
        int laneIndex,
        int zoneIndex,
        GameSnapshot snapshot,
        ulong opponentId)
    {
        /// Attacker is attacking defender
        if (attacker == null || attacker.attacksLeft <= 0) return false;

        var opponentSnap = snapshot.playerSnapshots[opponentId];

        var target = opponentSnap.board.GetLane(laneIndex).GetZone(zoneIndex);

        if (!SnapshotUtils.IsValidMonster(target))
        {
            /// That card isn't a monster, check the other zone for a monster
            target = SnapshotUtils.FindFirstValidMonsterInLaneExcluding(opponentSnap.board.GetLane(laneIndex), zoneIndex);
        }

        if (SnapshotUtils.IsValidMonster(target))
        {
            /// It is a monster (or monster in the other zone), resolve combat
            ResolveCombat(attacker, target, snapshot, attackerId, opponentId);
        }
        else
        {
            /// There's no monster, attack directly
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.AttackDirectDeclared,
                sourceCardID = attacker.cardData.instanceID,
                targetPlayerID = opponentId,
                message = $"{attacker.cardData.cardName} attacks player {opponentId}",
            });

            SnapshotUtils.Deal_DirectDamageToPlayer(
                attacker.cardData.attack,
                attacker,
                opponentId,
                ActionType.MonsterAttackedDirectDamage,
                "Direct attack for {damage} damage",
                snapshot);;
        }


        attacker.attacksLeft--;
        return true;
    }

    private static void ResolveCombat(BattleCardInstance attacker, BattleCardInstance defender, GameSnapshot snapshot, ulong attackerId, ulong defenderId)
    {

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.AttackMonsterDeclared,
                sourceCardID = attacker.cardData.instanceID,
                targetCardID = defender.cardData.instanceID,
                sourcePlayerID = attackerId,
                targetPlayerID = defenderId,
                message = $"{attacker.cardData.cardName} attacks player {defender.cardData.cardName}",
            });

        int damageAttacker = attacker.cardData.attack;
        int damageDefender = defender.cardData.attack;
        int attackerHPbefore = attacker.cardData.health;
        int defenderHPbefore = defender.cardData.health;

        // Defender takes damage if attacker has non-zero attack
        if (damageAttacker > 0)
        {
            SnapshotUtils.Deal_Damage_To_Monster(
            defender,
            attacker,
            damageAttacker,
            attackerId,
            defenderId,
            ActionType.MonsterAttackedMonsterResult,
            "",
            snapshot,
            suppressLogging: true);
        }

        // Attacker takes damage if defender has non-zero attack
        if (damageDefender > 0)
        {
            SnapshotUtils.Deal_Damage_To_Monster(
            attacker,
            defender,
            damageDefender,
            attackerId,
            defenderId,
            ActionType.MonsterAttackedMonsterResult,
            "",
            snapshot,
            suppressLogging: true);
        }

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            sourcePlayerID = attackerId,
            targetPlayerID = defenderId,
            actionType = ActionType.MonsterAttackedMonsterResult,
            sourceCardID = attacker.cardData.instanceID,
            targetCardID = defender.cardData.instanceID,
            sourceHPBefore = attackerHPbefore,
            targetHPBefore = defenderHPbefore,
            sourceHPAfter = Math.Max(0, attacker.cardData.health),
            targetHPAfter = Math.Max(0, defender.cardData.health),
            message = $"Final Result of {attacker.cardData.cardName} attacking {defender.cardData.cardName}"
        });

        if (!SnapshotUtils.VerifyDeath(defender, snapshot))
            {
                /// Survived Damage Logic
                MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
                attacker,
                defender,
                damageAttacker,
                defenderId,
                snapshot,
                TagActivationTiming.OnDamageSurvived,
                ActionType.MonsterAttackedMonsterResult
                );

            }
        if (!SnapshotUtils.VerifyDeath(attacker, snapshot))
        {
            /// Survived Damage Logic
                MonsterTagEffectRegistry.ApplyTagEffectsInOrder(
                defender,
                attacker,
                damageDefender,
                attackerId,
                snapshot,
                TagActivationTiming.OnDamageSurvived,
                ActionType.MonsterAttackedMonsterResult
                );
        }
    }

}


    
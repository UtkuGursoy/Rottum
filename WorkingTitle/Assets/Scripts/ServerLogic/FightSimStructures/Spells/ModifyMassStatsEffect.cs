using System.Collections.Generic;

public class ModifyStatsEffect : ISpellTagEffect
{
    private readonly string statType;      // "health" or "attack"
    private readonly string targetPlayer;  // "player", "opponent", or "both"
    private readonly string scope;         // "all" or "lane"
    private readonly bool isReducing;        // true = damage, false = heal / reduce attack

    public ModifyStatsEffect(string statType, string targetPlayer, string scope, bool isReducing = false)
    {
        this.statType = statType.ToLower();
        this.targetPlayer = targetPlayer.ToLower();
        this.scope = scope.ToLower();
        this.isReducing = isReducing;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        int amount = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard, tagIndex);
        if (amount < 0) amount = -amount;  // Always positive amount

        ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);

        List<ulong> affectedPlayers = new List<ulong>();
        if (targetPlayer == "player" || targetPlayer == "both") affectedPlayers.Add(location.PlayerId);
        if (targetPlayer == "opponent" || targetPlayer == "both") affectedPlayers.Add(opponentId);

        foreach (ulong playerId in affectedPlayers)
        {
            var playerSnap = snapshot.playerSnapshots[playerId];

            if (scope == "all")
            {
                int laneCount = playerSnap.board.LaneCount();
                for (int laneIndex = 0; laneIndex < laneCount; laneIndex++)
                {
                    var lane = playerSnap.board.GetLane(laneIndex);
                    ModifyLaneCards(lane, playerId, amount, laneIndex, snapshot, location);
                }
            }
            else if (scope == "lane")
            {
                var lane = playerSnap.board.GetLane(location.LaneIndex);
                ModifyLaneCards(lane, playerId, amount, location.LaneIndex, snapshot, location);
            }
        }
    }

    private void ModifyLaneCards(LaneBattleState lane, ulong playerId, int amount, int laneIndex, GameSnapshot snapshot, CardLocation location)
    {
        for (int zoneIndex = 0; zoneIndex < lane.ZoneCount(); zoneIndex++)
        {
            var card = lane.GetZone(zoneIndex);

            if (card == null || card.cardData.cardType != CardBase.CardType.Monster)
                continue;

            if (statType == "attack")
            {
                // Modify Attack
                var newcardData = card.cardData;
                int oldAttack = newcardData.attack;

                int newAttack;
                if (isReducing)
                {
                    // Damage reduces attack
                    newAttack = oldAttack - amount;
                    if (newAttack < 0) newAttack = 0;
                }
                else
                {
                    // Increase attack
                    newAttack = oldAttack + amount;
                }

                newcardData.attack = newAttack;
                card.cardData = newcardData;

                if (newAttack != oldAttack)
                {
                    GameBoard.Instance.actionLog.Add(new ActionLogEntry
                    {
                        actionType = ActionType.AttackModified,
                        sourcePlayerID = location.PlayerId,
                        sourceCardID = location.TagCard.cardData.instanceID,
                        targetCardID = card.cardData.instanceID,
                        targetATKBefore = oldAttack,
                        targetATKAfter = newAttack,
                        value = amount,
                        message = $"Spell {(isReducing ? "reduced" : "increased")} attack of {card.cardData.cardName} by {amount}"
                    });
                }
            }
            else if (statType == "health")
            {
                if (isReducing)
                {
                    // Damage using damage function
                    SnapshotUtils.Deal_Damage_To_Monster(
                        victim: card,
                        damage_source: location.TagCard,
                        damageAmount: amount,
                        damage_sourcePlayerId: location.PlayerId,
                        victimPlayerId: playerId,
                        actionType: ActionType.SpellDamagedMonster,
                        messageTemplate: $"Spell dealt {{damage}} damage to {{targetMonster}}",
                        snapshot: snapshot);
                }
                else
                {
                    // Heal directly
                    var newcardData = card.cardData;
                    newcardData.health += amount;
                    card.cardData = newcardData;

                    GameBoard.Instance.actionLog.Add(new ActionLogEntry
                    {
                        actionType = ActionType.MonsterHealthIncrease,
                        sourcePlayerID = location.PlayerId,
                        sourceCardID = location.TagCard.cardData.instanceID,
                        targetCardID = card.cardData.instanceID,
                        value = amount,
                        message = $"Spell healed {amount} health to {card.cardData.cardName}"
                    });
                }
            }
        }
    }
}

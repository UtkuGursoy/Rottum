using System;

public class Deal_Targeted_Damage : ISpellTagEffect
{
    private readonly string priority;  // "lowest" or "highest"
    private readonly string stat;      // "health" or "attack"

    public Deal_Targeted_Damage(string priority, string stat)
    {
        this.priority = priority.ToLower();
        this.stat = stat.ToLower();
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);
        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);
        var sourceCard = location.TagCard;
        int damage = SnapshotUtils.GetSpellNumberFromIndex(sourceCard, tagIndex);

        BattleCardInstance targetCard = null;
        int? bestValue = null;

        for (int i = 0; i < opponentLane.ZoneCount(); i++)
        {
            var card = opponentLane.GetZone(i);
            if (card == null || card.cardData.cardType != CardBase.CardType.Monster)
                continue;

            int statValue = stat switch
            {
                "health" => card.cardData.health,
                "attack" => card.cardData.attack,
                _ => throw new ArgumentException($"Invalid stat '{stat}'")
            };

            if (bestValue == null ||
                (priority == "lowest" && statValue < bestValue) ||
                (priority == "highest" && statValue > bestValue))
            {
                bestValue = statValue;
                targetCard = card;
            }
        }

        if (targetCard == null)
        {
            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.SpellFizzled,
                sourceCardID = sourceCard.cardData.instanceID,
                message = "No valid target, resolved without effect"
            });
            return;
        }

        SnapshotUtils.Deal_Damage_To_Monster(
            victim: targetCard,
            damage_source: sourceCard,
            damageAmount: damage,
            damage_sourcePlayerId: location.PlayerId,
            victimPlayerId: opponentId,
            actionType: ActionType.SpellDamagedMonster,
            messageTemplate: "Spell dealt {damage} damage to {targetMonster}",
            snapshot: snapshot);
    }
}

using System.Collections.Generic;
using System.Linq;

public class PositionAbandonedEffect : IMonsterTagEffect
{
    private readonly string targetPosition;

    private static readonly Dictionary<string, int> laneIndices = new()
    {
        { "Left", 0 },
        { "Middle", 1 },
        { "Right", 2 }
    };

    public PositionAbandonedEffect(string position)
    {
        targetPosition = position;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        if (!laneIndices.TryGetValue(targetPosition, out int targetLaneIndex))
            return;

        // Get player's lane at target lane index
        var playerLane = snapshot.playerSnapshots[location.PlayerId].board.GetLane(targetLaneIndex);
        bool playerLaneEmpty = Enumerable.Range(0, playerLane.ZoneCount())
                                        .All(zoneIndex => playerLane.GetZone(zoneIndex) == null);

        // Get opponent id
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);

        // Get opponent's lane at target lane index
        var opponentLane = snapshot.playerSnapshots[opponentId].board.GetLane(targetLaneIndex);
        bool opponentLaneEmpty = Enumerable.Range(0, opponentLane.ZoneCount())
                                          .All(zoneIndex => opponentLane.GetZone(zoneIndex) == null);

        // Check if both lanes are empty (all slots empty)
        if (playerLaneEmpty && opponentLaneEmpty)
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.PositionAbandonedBuffAttack;
            cardDataCopy.health += GameBalance.PositionAbandonedBuffHealth;
            location.TagCard.cardData = cardDataCopy;

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.BuffApplied,
                sourcePlayerID = location.PlayerId,
                sourceCardID = cardDataCopy.instanceID,
                sourceATKBefore = beforeATK,
                sourceATKAfter = cardDataCopy.attack,
                sourceHPBefore = beforeHealth,
                sourceHPAfter = cardDataCopy.health,
                message = $"Both players' {targetPosition} lanes empty buff applied"
            });
        }
    }
}

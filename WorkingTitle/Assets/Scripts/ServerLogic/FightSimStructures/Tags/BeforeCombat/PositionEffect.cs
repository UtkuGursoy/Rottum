using System.Collections.Generic;

public class PositionEffect : IMonsterTagEffect
{
    private readonly string targetPosition;

    // Map position names to lane indices
    private static readonly Dictionary<string, int> laneIndices = new()
    {
        { "Left", 0 },
        { "Middle", 1 },
        { "Right", 2 }
    };

    public PositionEffect(string position)
    {
        targetPosition = position;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        // Get the lane index for the target position
        if (!laneIndices.TryGetValue(targetPosition, out int targetLaneIndex))
            return; // invalid position, no effect

        // Check if the card's lane matches the target lane
        if (location.LaneIndex == targetLaneIndex)
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.PositionBuffAttack;
            cardDataCopy.health += GameBalance.PositionBuffHealth;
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
                message = $"{targetPosition} lane: buff applied"
            });
        }
    }
}
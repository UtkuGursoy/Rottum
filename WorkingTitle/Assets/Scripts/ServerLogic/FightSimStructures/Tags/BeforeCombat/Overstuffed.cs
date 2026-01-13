using System.Linq;


public class OverstuffedEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        // Get player's lane
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];
        var playerLane = playerSnap.board.GetLane(location.LaneIndex);

        // Get opponent's lane
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);

        // Function to check if a lane is completely full
        bool IsLaneFull(LaneBattleState lane)
        {
            for (int i = 0; i < lane.ZoneCount(); i++)
            {
                if (lane.GetZone(i) == null)
                    return false;
            }
            return true;
        }

        // Check if both lanes are full
        if (IsLaneFull(playerLane) && IsLaneFull(opponentLane))
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.OverstuffedBuffAttack;
            cardDataCopy.health += GameBalance.OverstuffedBuffHealth;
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
                message = "Both lanes are full: +5/+5 buff applied"
            });
        }

    }
}

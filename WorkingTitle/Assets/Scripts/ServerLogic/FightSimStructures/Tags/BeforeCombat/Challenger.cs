using System.Collections.Generic;
using System.Linq;
public class ChallengerEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);
        var opposingCard = opponentLane.GetZone(location.ZoneIndex);

        if (SnapshotUtils.IsValidMonster(opposingCard))
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.ChallengerBuffAttack;
            cardDataCopy.health += GameBalance.ChallengerBuffHealth;
            location.TagCard.cardData = cardDataCopy;

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.BuffApplied,
                sourcePlayerID = location.PlayerId,
                sourceCardID = location.TagCard.cardData.instanceID,
                sourceATKBefore = beforeATK,
                sourceATKAfter = location.TagCard.cardData.attack,
                sourceHPBefore = beforeHealth,
                sourceHPAfter = location.TagCard.cardData.health,
                message = $"Challenger buff applied successfully"
            });
        }
    }
}
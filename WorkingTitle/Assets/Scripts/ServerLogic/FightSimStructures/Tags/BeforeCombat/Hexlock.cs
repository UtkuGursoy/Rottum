using System.Collections.Generic;
using System.Linq;
public class HexlockEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];

        // Get the corresponding lane
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);

        for (int zoneIndex = 0; zoneIndex < opponentLane.ZoneCount(); zoneIndex++)
        {
            var opposingCard = opponentLane.GetZone(zoneIndex);

            if (opposingCard != null && opposingCard.cardData.cardType == CardBase.CardType.Spell)
            {
                GameBoard.Instance.actionLog.Add(new ActionLogEntry
                {
                    actionType = ActionType.SpellDestroyed, // Consider adding a distinct ActionType for spell destruction
                    sourcePlayerID = opponentId,
                    sourceCardID = opposingCard.cardData.instanceID,
                    message = $"Hexlock destroyed spell: {opposingCard.cardData.cardName} in lane {location.LaneIndex}"
                });
                SnapshotUtils.sendToGrave(opposingCard, snapshot);
            }
            
        }
    }
}
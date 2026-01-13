using System.Linq;


public class SanctuaryEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        ulong opponentId = snapshot.playerSnapshots.Keys.First(id => id != location.PlayerId);
        var opponentSnap = snapshot.playerSnapshots[opponentId];
        var opponentLane = opponentSnap.board.GetLane(location.LaneIndex);

        // Check for any enemy monsters in that lane
        bool noEnemyMonsters = true;
        for (int i = 0; i < opponentLane.ZoneCount(); i++)
        {
            var enemyCard = opponentLane.GetZone(i);
            if (enemyCard != null && enemyCard.cardData.cardType == CardBase.CardType.Monster)
            {
                noEnemyMonsters = false;
                break;
            }
        }

        if (noEnemyMonsters)
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.SanctuaryBuffAttack;
            cardDataCopy.health += GameBalance.SanctuaryBuffHealth;
            location.TagCard.cardData = cardDataCopy;

            GameBoard.Instance.actionLog.Add(new ActionLogEntry
            {
                actionType = ActionType.BuffApplied,
                sourcePlayerID = location.PlayerId,
                sourceCardID = location.TagCard.cardData.instanceID,
                sourceATKBefore = beforeATK,
                sourceATKAfter = cardDataCopy.attack,
                sourceHPBefore = beforeHealth,
                sourceHPAfter = cardDataCopy.health,
                message = "No enemy monsters in lane: +5/+5 buff applied"
            });
        }
    }
}

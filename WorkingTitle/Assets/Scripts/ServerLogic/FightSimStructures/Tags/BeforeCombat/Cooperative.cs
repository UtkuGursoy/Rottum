public class CooperativeEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.BeforeCombat;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        var playerSnap = snapshot.playerSnapshots[location.PlayerId];
        var lane = playerSnap.board.GetLane(location.LaneIndex);

        bool hasTeammateMonster = false;

        // Check if any other monster exists in the lane (excluding self)
        for (int i = 0; i < lane.ZoneCount(); i++)
        {
            if (i == location.ZoneIndex) continue; // skip self

            var otherCard = lane.GetZone(i);
            if (otherCard != null && otherCard.cardData.cardType == CardBase.CardType.Monster)
            {
                hasTeammateMonster = true;
                break;
            }
        }

        /// if teammates, apply buff
        if (hasTeammateMonster)
        {
            var cardDataCopy = location.TagCard.cardData;
            int beforeATK = cardDataCopy.attack;
            int beforeHealth = cardDataCopy.health;

            cardDataCopy.attack += GameBalance.CooperativeBuffAttack;
            cardDataCopy.health += GameBalance.CooperativeBuffHealth;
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
                message = "Cooperative buff applied successfully"
            });
        }
    }
}

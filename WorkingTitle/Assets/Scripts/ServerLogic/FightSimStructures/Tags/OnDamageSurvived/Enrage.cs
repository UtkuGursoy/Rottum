public class EnrageEffect : IMonsterTagEffect
{
    public TagActivationTiming ActivationTiming => TagActivationTiming.OnDamageSurvived;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot)
    {
        int ENRAGE_BUFF = GameBalance.EnrageAttackBuff;

        var card = location.TagCard;
        var data = card.cardData;
        int beforeATK = data.attack;
        data.attack += ENRAGE_BUFF;
        card.cardData = data;

        GameBoard.Instance.actionLog.Add(new ActionLogEntry
        {
            actionType = ActionType.MonsterEnraged,
            sourceCardID = card.cardData.instanceID,
            sourceATKBefore = beforeATK,
            sourceATKAfter = card.cardData.attack,
            message = $"{card.cardData.cardName} became Enraged and gained {ENRAGE_BUFF} attack!"
        });
    }
}

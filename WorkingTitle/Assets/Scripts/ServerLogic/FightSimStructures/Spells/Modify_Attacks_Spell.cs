using System;
public class ModifyAttacksSpell : ISpellTagEffect
{
    private readonly string targetPlayerType; // "player", "opponent", or "both"
    private readonly string scope; // "lane" or "all"

    private readonly string effectType;       // "increase" or "decrease"

    public ModifyAttacksSpell(string targetPlayerType = "player", string scope = "all", string effectType = "increase")
    {
        if (targetPlayerType != "player" && targetPlayerType != "opponent" && targetPlayerType != "both")
            throw new ArgumentException("targetPlayerType must be 'player', 'opponent', or 'both'");

        if (scope != "lane" && scope != "all")
            throw new ArgumentException("scope must be 'lane' or 'all'");

        if (effectType != "increase" && effectType != "decrease")
            throw new ArgumentException("effectType must be 'increase' or 'decrease'");

        this.targetPlayerType = targetPlayerType;
        this.scope = scope;
        this.effectType = effectType;
    }

    public TagActivationTiming ActivationTiming => TagActivationTiming.Spell;

    public void ApplyEffect(CardLocation location, GameSnapshot snapshot, int tagIndex)
    {
        int increment = SnapshotUtils.GetSpellNumberFromIndex(location.TagCard, tagIndex, true);

        // Adjust sign based on effectType
        if (effectType == "decrease")
            increment *= -1;
        
        
        var laneIndex = location.LaneIndex; // Needed if scope == "lane"

        // Helper to modify attacks for monsters of a player in a lane
        void ModifyAttacksForPlayerInLane(ulong playerId, int lane)
        {
            var playerSnap = snapshot.playerSnapshots[playerId];
            var board = playerSnap.board;
            var laneData = board.GetLane(lane);

            for (int zoneIndex = 0; zoneIndex < laneData.ZoneCount(); zoneIndex++)
            {
                var card = laneData.GetZone(zoneIndex);
                if (card != null && card.cardData.cardType == CardBase.CardType.Monster)
                {
                    card.attacksLeft += increment;
                }
            }
        }

        // Helper to modify attacks for monsters of a player on entire board
        void ModifyAttacksForPlayerAll(ulong playerId)
        {
            var playerSnap = snapshot.playerSnapshots[playerId];
            var board = playerSnap.board;

            for (int lane = 0; lane < board.LaneCount(); lane++)
            {
                var laneData = board.GetLane(lane);

                for (int zoneIndex = 0; zoneIndex < laneData.ZoneCount(); zoneIndex++)
                {
                    var card = laneData.GetZone(zoneIndex);
                    if (card != null && card.cardData.cardType == CardBase.CardType.Monster)
                    {
                        card.attacksLeft += increment;
                    }
                }
            }
        }

        // Apply based on targetPlayerType and scope
        if (targetPlayerType == "player" || targetPlayerType == "both")
        {
            if (scope == "lane")
                ModifyAttacksForPlayerInLane(location.PlayerId, laneIndex);
            else
                ModifyAttacksForPlayerAll(location.PlayerId);
        }

        if (targetPlayerType == "opponent" || targetPlayerType == "both")
        {
            ulong opponentId = SnapshotUtils.GetOpponentId(location.PlayerId, snapshot);
            if (scope == "lane")
                ModifyAttacksForPlayerInLane(opponentId, laneIndex);
            else
                ModifyAttacksForPlayerAll(opponentId);
        }

        // No Log Required, just modified attacks

    }
}



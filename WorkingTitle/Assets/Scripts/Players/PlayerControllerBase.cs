
using System.Collections.Generic;
using System.Diagnostics;

public abstract class PlayerControllerBase
{
    public abstract ulong clientID { get; }
    public abstract PlayerState PlayerState { get; }
    public abstract void ChooseClass(CardBase.CardClass chosenClass);

    public PlayerBoardState RandomMove()
    {
        ZoneState[] zones = new ZoneState[6];
        System.Random rand = new System.Random();

        List<CardData> handCards = new List<CardData>();
        foreach (var c in PlayerState.hand)
        {
            handCards.Add(c);
        }
        HashSet<CardData> placedCards = new HashSet<CardData>();
        HashSet<int> StinkyLanes = new HashSet<int>();

        // === Step 1: Place Stinky cards in completely empty lanes ===
        foreach (var card in handCards)
        {
            if (placedCards.Contains(card)) continue;

            if (!card.HasTag(MonsterCard.Tag.Stinky)) continue;

            List<int> emptyLaneIndices = new List<int>();
            for (int lane = 0; lane < 3; lane++)
            {
                /// Set lanes that are empty
                int z1 = lane * 2;
                int z2 = z1 + 1;
                if (!zones[z1].hasCard && !zones[z2].hasCard)
                    emptyLaneIndices.Add(lane);
            }

            if (emptyLaneIndices.Count == 0) break;
            /// Randomly put into one of those lanes
            int chosenLane = emptyLaneIndices[rand.Next(emptyLaneIndices.Count)];
            int zoneOffset = rand.Next(2);
            int zoneIndex = chosenLane * 2 + zoneOffset;

            zones[zoneIndex] = new ZoneState { card = card, hasCard = true };
            placedCards.Add(card);
            StinkyLanes.Add(chosenLane);
        }

        // === Step 2: Place remaining non-Coop cards, avoiding Stinky lanes if they're monsters ===
        foreach (var card in handCards)
        {
            if (placedCards.Contains(card)) continue;

            if (card.HasTag(MonsterCard.Tag.Cooperative)) continue; // defer Coops to last

            List<int> availableZoneIndices = new List<int>();
            for (int i = 0; i < zones.Length; i++)
            {
                int lane = i / 2;
                bool isMonster = card.cardType == CardBase.CardType.Monster;

                /// If not a monster, or not a Stinky lane, this zone is available
                if (!zones[i].hasCard && (!isMonster || !StinkyLanes.Contains(lane)))
                    availableZoneIndices.Add(i);
            }

            if (availableZoneIndices.Count == 0) break;

            /// Randomly put in an available lane
            int chosenIndex = availableZoneIndices[rand.Next(availableZoneIndices.Count)];
            zones[chosenIndex] = new ZoneState { card = card, hasCard = true };
            placedCards.Add(card);
        }

        // === Step 3: Place Coop cards — prefer partially filled lanes, then empty ones ===
        foreach (var card in handCards)
        {
            if (placedCards.Contains(card)) continue;
            if (!card.HasTag(MonsterCard.Tag.Cooperative)) continue;

            List<int> halfFullLanes = new List<int>();
            List<int> emptyLanes = new List<int>();

            for (int lane = 0; lane < 3; lane++)
            {
                if (StinkyLanes.Contains(lane)) continue; // avoid pairing with Stinky

                int z1 = lane * 2;
                int z2 = z1 + 1;
                int count = (zones[z1].hasCard ? 1 : 0) + (zones[z2].hasCard ? 1 : 0);

                /// Look for halfFull and empty lanes
                if (count == 1) halfFullLanes.Add(lane);
                else if (count == 0) emptyLanes.Add(lane);
            }

            int chosenLane = -1;
            if (halfFullLanes.Count > 0)
                chosenLane = halfFullLanes[rand.Next(halfFullLanes.Count)];
            else if (emptyLanes.Count > 0)
                chosenLane = emptyLanes[rand.Next(emptyLanes.Count)];

            if (chosenLane != -1)
            {
                /// Wasn't an empty or half-full lane, so must put it in whatever is left
                int z1 = chosenLane * 2;
                int z2 = z1 + 1;
                int zoneIndex = !zones[z1].hasCard ? z1 : z2;

                zones[zoneIndex] = new ZoneState { card = card, hasCard = true };
                placedCards.Add(card);
            }
        }

        // === Final board ===
        return new PlayerBoardState
        {
            lane0 = new LaneState { zone1 = zones[0], zone2 = zones[1] },
            lane1 = new LaneState { zone1 = zones[2], zone2 = zones[3] },
            lane2 = new LaneState { zone1 = zones[4], zone2 = zones[5] }
        };
    }


}



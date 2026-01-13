using UnityEngine;
using System.Text;
using System.Collections.Generic;

public static class SnapshotPrinter
{
    public static void PrintSnapshot(GameSnapshot snapshot)
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== Game Snapshot ===");
        sb.AppendLine("Client to Board Side Mapping:");
        foreach (var kvp in snapshot.clientToBoardSide)
        {
            sb.AppendLine($"ClientId: {kvp.Key} => BoardSide: {kvp.Value}");
        }

        foreach (var playerEntry in snapshot.playerSnapshots)
        {
            ulong clientId = playerEntry.Key;
            PlayerSnapshot playerSnap = playerEntry.Value;

            sb.AppendLine($"\nPlayer {clientId} Snapshot:");

            sb.AppendLine("Hand:");
            PrintCardList(sb, playerSnap.hand);

            sb.AppendLine("Grave:");
            PrintCardList(sb, playerSnap.grave);

            sb.AppendLine("Deck:");
            PrintCardList(sb, playerSnap.deck);

            sb.AppendLine("Board:");
            PrintBoard(sb, playerSnap.board);

            sb.AppendLine($"DamageTaken: {playerSnap.damageTaken}");
        }

        Debug.Log(sb.ToString());
    }

    private static void PrintCardList(StringBuilder sb, List<BattleCardInstance> cards)
    {
        if (cards == null || cards.Count == 0)
        {
            sb.AppendLine("  (empty)");
            return;
        }
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i].cardData;
            sb.AppendLine($"  [{i}] {card.cardName} (ATK: {card.attack}, HP: {card.health}, Class: {card.cardClass}, Type: {card.cardType})");
        }
    }

    private static void PrintBoard(StringBuilder sb, PlayerBoardBattleState board)
    {
        if (board == null)
        {
            sb.AppendLine("  (no board)");
            return;
        }

        void PrintZone(string zoneName, BattleCardInstance cardInstance)
        {
            if (cardInstance != null)
            {
                var c = cardInstance.cardData;
                sb.AppendLine($"  {c})");
            }
            else
            {
                sb.AppendLine($"  {zoneName}: (empty)");
            }
        }

        PrintZone("Lane0 Zone1", board.lane0.zone1);
        PrintZone("Lane0 Zone2", board.lane0.zone2);
        PrintZone("Lane1 Zone1", board.lane1.zone1);
        PrintZone("Lane1 Zone2", board.lane1.zone2);
        PrintZone("Lane2 Zone1", board.lane2.zone1);
        PrintZone("Lane2 Zone2", board.lane2.zone2);
    }
}

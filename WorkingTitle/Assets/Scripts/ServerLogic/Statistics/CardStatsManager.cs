using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using System.Linq;

public static class CardStatsManager
{
    private static Dictionary<CardIdentifier, CardStats> cardStats = new();

    public static void RecordWin(CardData card)
    {
        var id = new CardIdentifier(card);
        if (!cardStats.ContainsKey(id))
            cardStats[id] = new CardStats();

        cardStats[id].RecordWin();
    }

    public static void RecordLoss(CardData card)
    {
        var id = new CardIdentifier(card);
        if (!cardStats.ContainsKey(id))
            cardStats[id] = new CardStats();

        cardStats[id].RecordLoss();
    }

    public static void RecordDraw(CardData card)
    {
        var id = new CardIdentifier(card);
        if (!cardStats.ContainsKey(id))
            cardStats[id] = new CardStats();

        cardStats[id].RecordTie();
    }


    public static void ResetStats()
    {
        cardStats.Clear();
    }

    public static Dictionary<CardIdentifier, CardStats> GetAllStats() => cardStats;

    public static void RecordCardsPlayedThisRound(Dictionary<ulong, PlayerBoardState> submittedBoards)
    {
        foreach (var kvp in submittedBoards)
        {
            ulong clientId = kvp.Key;
            PlayerBoardState boardState = kvp.Value;

            var player = PlayerManager.Instance.GetPlayerById(clientId);
            if (player == null)
            {
                Debug.LogWarning($"CardStatsManager.RecordCardsPlayedThisRound: Player with ID {clientId} not found.");
                continue;
            }

            List<CardData> playedCards = ExtractCardsFromBoard(boardState);

            player.PlayerState.cardsPlayedThisRound.AddRange(playedCards);
        }
    }

    private static List<CardData> ExtractCardsFromBoard(PlayerBoardState boardState)
    {
        List<CardData> cards = new List<CardData>();

        foreach (var zone in PlayerBoardState.GetAllZones(boardState))
        {
            if (zone.hasCard)
            {
                cards.Add(zone.card);
            }
        }

        return cards;
    }

    public static void RecordDrawForCardsPlayedThisRound(ulong player1Id, ulong player2Id)
    {
        var player1 = PlayerManager.Instance.GetPlayerById(player1Id);
        var player2 = PlayerManager.Instance.GetPlayerById(player2Id);

        foreach (var card in player1.PlayerState.cardsPlayedThisRound)
        {
            RecordDraw(card);
        }
        player1.PlayerState.cardsPlayedThisRound.Clear();

        foreach (var card in player2.PlayerState.cardsPlayedThisRound)
        {
            RecordDraw(card);
        }
        player2.PlayerState.cardsPlayedThisRound.Clear();
    }


    public static void RecordWinAndClearCardsPlayed(ulong winnerId, ulong loserId)
    {
        var winner = PlayerManager.Instance.GetPlayerById(winnerId);
        var loser = PlayerManager.Instance.GetPlayerById(loserId);

        if (winner == null)
        {
            Debug.LogWarning($"RecordWinAndClearCardsPlayed: Winner player with ID {winnerId} not found.");
            return;
        }

        if (loser == null)
        {
            Debug.LogWarning($"RecordWinAndClearCardsPlayed: Loser player with ID {loserId} not found.");
            return;
        }

        foreach (var card in winner.PlayerState.cardsPlayedThisRound)
        {
            RecordWin(card);
        }

        foreach (var card in loser.PlayerState.cardsPlayedThisRound)
        {
            RecordLoss(card);
        }

        winner.PlayerState.cardsPlayedThisRound.Clear();
        loser.PlayerState.cardsPlayedThisRound.Clear();
    }

    public static void ExportToCSV(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("CardName,CardClass,Category,Attack,Health,CardType,Tag1,Tag2,Wins,Losses,WinRate");

        // Sort by WinRate descending
        foreach (var entry in cardStats
            .OrderBy(e => e.Key.internalCategory.ToString())
            .ThenByDescending(e => e.Value.WinRate))
        {
            var id = entry.Key;
            var stats = entry.Value;

            string tag1 = "";
            string tag2 = "";

            if (id.cardType == CardBase.CardType.Monster)
            {
                tag1 = id.monsterTags.Count > 0 ? id.monsterTags[0] : "";
                tag2 = id.monsterTags.Count > 1 ? id.monsterTags[1] : "";
            }
            else if (id.cardType == CardBase.CardType.Spell)
            {
                tag1 = id.spellEffects.Count > 0 ? id.spellEffects[0] : "";
                tag2 = id.spellEffects.Count > 1 ? id.spellEffects[1] : "";
            }

            sb.AppendLine($"{id.cardName},{id.cardClass},{id.internalCategory.ToString()},{id.originalAttack},{id.originalHealth},{id.cardType},{tag1},{tag2},{stats.Wins},{stats.Losses},{stats.WinRate:P2}");
        }

        System.IO.File.WriteAllText(filePath, sb.ToString());
        Debug.Log($"Exported card stats to {filePath}");
    }


}

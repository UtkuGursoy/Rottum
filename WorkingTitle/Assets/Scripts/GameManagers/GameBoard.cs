using UnityEngine;
using UnityEditor;
using Unity.Netcode;
using System.IO;
using System.Collections.Generic;
using UnityEngine.XR;
using System;
using System.Linq;
using UnityEngine.Analytics;

public class GameBoard : NetworkBehaviour
{
    public static GameBoard Instance;

    private ulong player0ClientId;
    private ulong player1ClientId;

    public ulong Player0ClientId => player0ClientId;
    public ulong Player1ClientId => player1ClientId;

    // Board states for players
    public NetworkVariable<PlayerBoardState> player0Board = new NetworkVariable<PlayerBoardState>();
    public NetworkVariable<PlayerBoardState> player1Board = new NetworkVariable<PlayerBoardState>();

    public NetworkList<ActionLogEntry> actionLog = new NetworkList<ActionLogEntry>();

    // Match scores for players
    public NetworkVariable<int> player0MatchScore = new NetworkVariable<int>();
    public NetworkVariable<int> player1MatchScore = new NetworkVariable<int>();

    // Graves for players 
    public NetworkList<CardData> player0Grave = new NetworkList<CardData>();
    public NetworkList<CardData> player1Grave = new NetworkList<CardData>();

    // Cards drawn next count for players
    public NetworkVariable<int> player0CardsDrawnNext = new NetworkVariable<int>(3);
    public NetworkVariable<int> player1CardsDrawnNext = new NetworkVariable<int>(3);

    // Player classes
    public NetworkVariable<CardBase.CardClass> player0Class = new NetworkVariable<CardBase.CardClass>();
    public NetworkVariable<CardBase.CardClass> player1Class = new NetworkVariable<CardBase.CardClass>();

    // Series score for players
    public NetworkVariable<int> player0SeriesScore = new NetworkVariable<int>();
    public NetworkVariable<int> player1SeriesScore = new NetworkVariable<int>();

    public NetworkVariable<int> player0DeckCount = new NetworkVariable<int>();
    public NetworkVariable<int> player1DeckCount = new NetworkVariable<int>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    // Remove lane init from OnNetworkSpawn
    public override void OnNetworkSpawn()
    {

        // Leave empty or keep minimal logic
    }

    // Public method to initialize the board once players exist
    public void Initialize(ulong p0ClientId, ulong p1ClientId,bool DebugMode=false)
    {
        if (!IsServer) return;

        var allPlayers = PlayerManager.Instance.AllPlayers;
        var p0 = allPlayers.FirstOrDefault(p => p.PlayerState.isPlayer0.Value);
        var p1 = allPlayers.FirstOrDefault(p => !p.PlayerState.isPlayer0.Value);

        if (p0 == null || p1 == null)
        {
            Debug.Log(DebugMode);
            Debug.LogError("GameBoard.Initialize: Failed to identify Player 0 and Player 1 based on isPlayer0 flag.");
            if (!DebugMode) { return; }
        }



        player0ClientId = p0.PlayerState.clientID.Value;
        player1ClientId = p1.PlayerState.clientID.Value;

        Debug.Log($"GameBoard initialized with Player0: {p0ClientId}, Player1: {p1ClientId}");

        PlayerBoardState emptyBoard = CreateEmptyBoard();

        player0Board.Value = emptyBoard;
        player1Board.Value = emptyBoard;

        player0MatchScore.Value = 0;
        player1MatchScore.Value = 0;

        player0Grave.Clear();
        player1Grave.Clear();

        player0CardsDrawnNext.Value = 3;
        player1CardsDrawnNext.Value = 3;

        player0SeriesScore.Value = 0;
        player1SeriesScore.Value = 0;

        player0DeckCount.Value = 0;
        player1DeckCount.Value = 0;

        player0Class.Value = CardBase.CardClass.Neutral;
        player1Class.Value = CardBase.CardClass.Neutral;
    }

    public PlayerBoardState GetBoardForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        bool isPlayer0 = player.PlayerState.isPlayer0.Value;
        if (!getOpponent)
        {
            return isPlayer0 ? player0Board.Value : player1Board.Value;
        }
        else
        {
            return isPlayer0 ? player1Board.Value : player0Board.Value;
        }
    }


    public int GetMatchScoreForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return -1; // dummy default score

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0MatchScore.Value : player1MatchScore.Value;
        else
            return isPlayer0 ? player1MatchScore.Value : player0MatchScore.Value;
    }






    public NetworkList<CardData> GetGraveForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return new NetworkList<CardData>(); // dummy empty grave list

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0Grave : player1Grave;
        else
            return isPlayer0 ? player1Grave : player0Grave;
    }


    public int GetGraveCoutForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return 0;

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0Grave.Count : player1Grave.Count;
        else
            return isPlayer0 ? player1Grave.Count : player0Grave.Count;
    }


    public int GetCardsDrawnNextForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return -1; // dummy default value

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0CardsDrawnNext.Value : player1CardsDrawnNext.Value;
        else
            return isPlayer0 ? player1CardsDrawnNext.Value : player0CardsDrawnNext.Value;
    }




    public void SetCardsDrawnNext(ulong clientId, int cardsCount)
    {
        if (!IsServer) return;

        bool isPlayer0 = PlayerManager.Instance.GetPlayerById(clientId).PlayerState.isPlayer0.Value;

        if (isPlayer0)
        {
            player0CardsDrawnNext.Value = cardsCount;
        }

        else
        {
            player1CardsDrawnNext.Value = cardsCount;
        }
            
    }


    public int GetSeriesScoreForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return -1; // dummy default value

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0SeriesScore.Value : player1SeriesScore.Value;
        else
            return isPlayer0 ? player1SeriesScore.Value : player0SeriesScore.Value;
    }



    public int GetDeckCountForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return -1; // dummy default value

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;


        if (!getOpponent)
            return isPlayer0 ? player0DeckCount.Value : player1DeckCount.Value;
        else
            return isPlayer0 ? player1DeckCount.Value : player0DeckCount.Value;
    }



    public void SetDeckCountForClient(ulong clientId, int deckCount)
    {
        if (!IsServer) return;

        bool isPlayer0 = PlayerManager.Instance.GetPlayerById(clientId).PlayerState.isPlayer0.Value;

        if (isPlayer0)
            player0DeckCount.Value = deckCount;
        else
            player1DeckCount.Value = deckCount;
    }



    public CardBase.CardClass GetPlayerClassForClient(ulong clientId, bool getOpponent = false)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
            return CardBase.CardClass.Neutral; // dummy default class (replace with actual default if needed)

        bool isPlayer0 = player.PlayerState.isPlayer0.Value;

        if (!getOpponent)
            return isPlayer0 ? player0Class.Value : player1Class.Value;
        else
            return isPlayer0 ? player1Class.Value : player0Class.Value;
    }



    public void SetPlayerClassForClient(ulong clientId, CardBase.CardClass newClass)
    {
        if (!IsServer) return; // Only server sets network variables

        bool isPlayer0 = PlayerManager.Instance.GetPlayerById(clientId).PlayerState.isPlayer0.Value;

        if (isPlayer0)
            player0Class.Value = newClass;
        else
            player1Class.Value = newClass;
    }



    public void UpdateBoard(Dictionary<ulong, PlayerBoardState> submittedBoards)
    {
        if (!IsServer) return;

        foreach (var entry in submittedBoards)
        {
            ulong clientId = entry.Key;
            PlayerBoardState boardState = entry.Value;

            if (clientId == player0ClientId)
            {
                player0Board.Value = boardState;
            }
            else if (clientId == player1ClientId)
            {
                player1Board.Value = boardState;
            }
            else
            {
                Debug.LogWarning($"Unknown clientId {clientId} in UpdateBoard");
            }

        }
    }

    public bool validMove(ulong clientID, PlayerBoardState candidateState)
    {

        var player = PlayerManager.Instance.GetPlayerById(clientID);
        if (player == null)
        {
            return false;
        }

        var networkHand = player.PlayerState.hand;
        for (int i = 0; i < networkHand.Count; i++)
        {
            var card = networkHand[i];
        }

        var tempHand = DeckUtils.NetworkListToList(networkHand);
        for (int i = 0; i < tempHand.Count; i++)
        {
            var card = tempHand[i];
        }

        int zoneIndex = 0;
        foreach (var zone in PlayerBoardState.GetAllZones(candidateState))
        {
            if (zone.hasCard && zone.card != null)
            {
            }
            else
            {
            }
            zoneIndex++;
        }

        // Helper to validate and consume a card
        bool TryUseCard(ZoneState zone)
        {

            if (!zone.hasCard)
            {
                return true;
            }

            if (tempHand.Remove(zone.card))
            {
                return true;
            }

            // Card not in hand — invalid move
            Debug.LogWarning($"[TryUseCard] Invalid move: Tried to play {zone.card.cardName}, {zone.card.instanceID}, but it was not in hand. Current tempHand:");
            for (int i = 0; i < tempHand.Count; i++)
            {
                var c = tempHand[i];
            }
            return false;
        }


        foreach (var zone in PlayerBoardState.GetAllZones(candidateState))
        {

            if (!TryUseCard(zone))
            {
                return false;
            }
        }

        return true;
    }





    internal void ApplySnapshot(GameSnapshot serverSnapshot, bool recordStats = false)
    {
        if (!IsServer) return;

        AwardMatchPointsBasedOnDamage(serverSnapshot, recordStats);

        foreach (var kvp in serverSnapshot.playerSnapshots)
        {
            ulong clientId = kvp.Key;
            PlayerSnapshot snapshot = kvp.Value;

            var player = PlayerManager.Instance.GetPlayerById(clientId);
            if (player == null)
            {
                Debug.LogWarning($"ApplySnapshot: Player with ID {clientId} not found.");
                continue;
            }

            var playerState = player.PlayerState;

            ReplaceNetworkList(playerState.hand, snapshot.hand);
            ReplaceNetworkList(GetGraveForClient(clientId), snapshot.grave);
            ReplaceNetworkList(playerState.deck, snapshot.deck);

            SetCardsDrawnNext(clientId, snapshot.cardsDrawnNext); ;

            PlayerBoardState restoredBoard = ConvertBattleToBoard(snapshot.board);

            if (clientId == player0ClientId)
                player0Board.Value = restoredBoard;
            else if (clientId == player1ClientId)
                player1Board.Value = restoredBoard;
            else
                Debug.LogWarning($"ApplySnapshot: Unknown clientId {clientId} when applying board.");
        }
        // SnapshotPrinter.PrintSnapshot(GameManager.Instance.serverSnapshot);
        // if (player1DeckCount.Value > 20 || player0DeckCount.Value > 20)
        // {
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        //     throw new InvalidOperationException("Deck Count cannot be greater than 20.");
        // }
        if (!recordStats)
            Debug.Log("GameBoard restored from snapshot.");
    }
    private void ReplaceNetworkList(NetworkList<CardData> target, List<BattleCardInstance> source)
    {
        target.Clear();
        foreach (var battleCard in source)
        {
            target.Add(battleCard.cardData);
        }
    }

    private PlayerBoardState ConvertBattleToBoard(PlayerBoardBattleState battleState)
    {
        PlayerBoardState pbState = new PlayerBoardState();

        ZoneState Convert(BattleCardInstance battleCard)
        {
            return (battleCard != null)
                ? new ZoneState { hasCard = true, card = battleCard.cardData }
                : new ZoneState { hasCard = false };
        }

        pbState.lane0.zone1 = Convert(battleState.lane0.zone1);
        pbState.lane0.zone2 = Convert(battleState.lane0.zone2);
        pbState.lane1.zone1 = Convert(battleState.lane1.zone1);
        pbState.lane1.zone2 = Convert(battleState.lane1.zone2);
        pbState.lane2.zone1 = Convert(battleState.lane2.zone1);
        pbState.lane2.zone2 = Convert(battleState.lane2.zone2);

        return pbState;
    }

    private void AwardMatchPointsBasedOnDamage(GameSnapshot snapshot, bool recordStats = false)
    {
        if (snapshot.playerSnapshots.Count != 2)
        {
            Debug.LogWarning("AwardMatchPointsBasedOnDamage: Expected exactly 2 player snapshots.");
            return;
        }

        // Extract player snapshots by client ID
        var playerSnapshots = new List<KeyValuePair<ulong, PlayerSnapshot>>(snapshot.playerSnapshots);

        ulong player1Id = playerSnapshots[0].Key;
        int damage1 = playerSnapshots[0].Value.damageTaken;

        ulong player2Id = playerSnapshots[1].Key;
        int damage2 = playerSnapshots[1].Value.damageTaken;

        if (damage1 == damage2)
        {
            if (recordStats) { CardStatsManager.RecordDrawForCardsPlayedThisRound(player1Id, player2Id); }
            if (!recordStats) Debug.Log("NO match point awarded: Both players have equal damageTaken.");
            return;
        }

        ulong winnerId = damage1 < damage2 ? player1Id : player2Id;
        AwardMatchPointToPlayer(winnerId, recordStats);

    }

    //TODO MakePrivate
    public void AwardMatchPointToPlayer(ulong winnerId, bool recordStats = false)
    {
        if (!recordStats) { Debug.Log($"Awarding match to player, ID = {winnerId}"); }
        ulong loserId = (winnerId == player0ClientId) ? player1ClientId :
                   (winnerId == player1ClientId) ? player0ClientId : 0;

        if (recordStats) { CardStatsManager.RecordWinAndClearCardsPlayed(winnerId, loserId); }

        if (winnerId == player0ClientId)
        {
            player0MatchScore.Value++;
            if (!recordStats) Debug.Log($"Match point awarded to Player 0 (ClientId: {winnerId}).");
        }
        else
        {
            player1MatchScore.Value++;
            if (!recordStats) Debug.Log($"Match point awarded to Player 1 (ClientId: {winnerId}).");
        }

    }

    public void NextTurn()
    {
        if (!IsServer) return;
        // Process player 0
        ProcessPlayerNextTurn(player0ClientId, ref player0Board);

        // Process player 1
        ProcessPlayerNextTurn(player1ClientId, ref player1Board);
    }

    private void ProcessPlayerNextTurn(ulong clientId, ref NetworkVariable<PlayerBoardState> playerBoard)
    {
        var player = PlayerManager.Instance.GetPlayerById(clientId);
        if (player == null)
        {
            Debug.LogWarning($"NextTurn: Player with ID {clientId} not found.");
            return;
        }

        var playerState = player.PlayerState;

        // Move all cards on board to graveyard
        MoveBoardCardsToGrave(playerBoard.Value, GetGraveForClient(clientId));

        // Clear board
        playerBoard.Value = CreateEmptyBoard();

        // Draw number of cards from deck to hand
        DeckUtils.DrawCardsInPlace(playerState.deck, GetGraveForClient(clientId), playerState.hand, GetCardsDrawnNextForClient(clientId), clientId);

        // Reset CardsDrawnNext to 3
        player0CardsDrawnNext.Value = 3;
        player1CardsDrawnNext.Value = 3;

    }

    private void MoveBoardCardsToGrave(PlayerBoardState board, NetworkList<CardData> grave)
    {
        foreach (var zone in PlayerBoardState.GetAllZones(board))
        {
            if (zone.hasCard)
            {
                var card = zone.card;
                card.resetStats();

                if (card.cardType!= CardBase.CardType.TokenMonster){grave.Add(card);}
                
            }
        }
    }


    private PlayerBoardState CreateEmptyBoard()
    {
        return new PlayerBoardState
        {
            lane0 = new LaneState { zone1 = new ZoneState(), zone2 = new ZoneState() },
            lane1 = new LaneState { zone1 = new ZoneState(), zone2 = new ZoneState() },
            lane2 = new LaneState { zone1 = new ZoneState(), zone2 = new ZoneState() }
        };
    }

    public void resetAfterMatch()
    {
        player0Board.Value = CreateEmptyBoard();
        player1Board.Value = CreateEmptyBoard();
        player0MatchScore.Value = 0;
        player1MatchScore.Value = 0;
        player0CardsDrawnNext.Value = 3;
        player0CardsDrawnNext.Value = 3;
        player0Grave.Clear();
        player1Grave.Clear();
        actionLog.Clear();

    }


    public void PrintGameBoardState()
    {

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine("=== GameBoard State ===");

        sb.AppendLine($"Player0ClientId: {player0ClientId}");
        sb.AppendLine($"Player1ClientId: {player1ClientId}");

        sb.AppendLine("\n--- Player 0 ---");
        AppendPlayerInfo(sb, player0ClientId, player0Board.Value, player0MatchScore.Value, player0SeriesScore.Value,
            player0CardsDrawnNext.Value, player0DeckCount.Value, player0Class.Value, player0Grave);

        sb.AppendLine("\n--- Player 1 ---");
        AppendPlayerInfo(sb, player1ClientId, player1Board.Value, player1MatchScore.Value, player1SeriesScore.Value,
            player1CardsDrawnNext.Value, player1DeckCount.Value, player1Class.Value, player1Grave);

        Debug.Log(sb.ToString());
    }



    private void AppendPlayerInfo(System.Text.StringBuilder sb, ulong clientId, PlayerBoardState board, int matchScore, int seriesScore, int cardsDrawnNext, int deckCount, CardBase.CardClass playerClass, NetworkList<CardData> grave)
    {
        sb.AppendLine($"Client ID: {clientId}");
        sb.AppendLine($"Match Score: {matchScore}");
        sb.AppendLine($"Series Score: {seriesScore}");
        sb.AppendLine($"Cards Drawn Next: {cardsDrawnNext}");
        sb.AppendLine($"Deck Count: {deckCount}");
        sb.AppendLine($"Class: {playerClass}");

        sb.AppendLine("Board:");
        int zoneIndex = 0;
        foreach (var zone in PlayerBoardState.GetAllZones(board))
        {
            if (zone.hasCard && zone.card != null)
                sb.AppendLine($"  Zone {zoneIndex++}: {zone.card.cardName} (ID: {zone.card.instanceID})");
            else
                sb.AppendLine($"  Zone {zoneIndex++}: Empty");
        }

        sb.AppendLine("Graveyard:");
        foreach (var card in grave)
        {
            sb.AppendLine($"  {card.cardName} (ID: {card.instanceID})");
        }
    }


}



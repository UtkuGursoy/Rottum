using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;
#nullable enable

public static class SnapshotFactory
{
    private static readonly Stack<GameSnapshot> _snapshotPool = new();
    private static readonly Stack<PlayerSnapshot> _playerSnapshotPool = new();

    private const int PoolWarmSize = 8;

    static SnapshotFactory()
    {
        // Pre-warm the pool with a few snapshots to avoid first-frame hiccup
        for (int i = 0; i < PoolWarmSize; i++)
        {
            _snapshotPool.Push(new GameSnapshot
            {
                playerSnapshots = new Dictionary<ulong, PlayerSnapshot>(),
                clientToBoardSide = new Dictionary<ulong, int>()
            });

            _playerSnapshotPool.Push(new PlayerSnapshot
            {
                hand = new List<BattleCardInstance>(),
                grave = new List<BattleCardInstance>(),
                deck = new List<BattleCardInstance>(),
                board = new PlayerBoardBattleState()
            });
        }
    }

    private static GameSnapshot GetSnapshot()
    {
        if (_snapshotPool.Count > 0)
        {
            var snap = _snapshotPool.Pop();
            snap.playerSnapshots.Clear();
            snap.clientToBoardSide.Clear();
            return snap;
        }

        return new GameSnapshot
        {
            playerSnapshots = new Dictionary<ulong, PlayerSnapshot>(),
            clientToBoardSide = new Dictionary<ulong, int>()
        };
    }

    public static void Recycle(GameSnapshot snapshot)
    {
        // Recycle nested PlayerSnapshots first
        foreach (var psnap in snapshot.playerSnapshots.Values)
        {
            RecyclePlayerSnapshot(psnap);
        }

        snapshot.playerSnapshots.Clear();
        snapshot.clientToBoardSide.Clear();

        _snapshotPool.Push(snapshot);
    }

    private static PlayerSnapshot GetPlayerSnapshot()
    {
        if (_playerSnapshotPool.Count > 0)
        {
            var psnap = _playerSnapshotPool.Pop();
            // Clear collections and reset fields for reuse
            psnap.hand.Clear();
            psnap.grave.Clear();
            psnap.deck.Clear();
            psnap.matchScore = 0;
            psnap.cardsDrawnNext = 3;
            psnap.damageTaken = 0;

            ResetPlayerBoardBattleState(psnap.board);

            return psnap;
        }

        // Create fresh if pool empty
        return new PlayerSnapshot
        {
            hand = new List<BattleCardInstance>(),
            grave = new List<BattleCardInstance>(),
            deck = new List<BattleCardInstance>(),
            board = new PlayerBoardBattleState()
        };
    }

    public static void RecyclePlayerSnapshot(PlayerSnapshot snapshot)
    {
        snapshot.hand.Clear();
        snapshot.grave.Clear();
        snapshot.deck.Clear();

        snapshot.matchScore = 0;
        snapshot.cardsDrawnNext = 3;
        snapshot.damageTaken = 0;

        ResetPlayerBoardBattleState(snapshot.board);

        _playerSnapshotPool.Push(snapshot);
    }

    private static void ResetPlayerBoardBattleState(PlayerBoardBattleState board)
    {
        ResetLaneBattleState(board.lane0);
        ResetLaneBattleState(board.lane1);
        ResetLaneBattleState(board.lane2);
    }

    private static void ResetLaneBattleState(LaneBattleState lane)
    {
        lane.zone1 = null;
        lane.zone2 = null;
    }

    // Copy board content from source to target (both PlayerBoardBattleState)
    private static void CopyBoardState(PlayerBoardBattleState target, PlayerBoardBattleState source)
    {
        target.lane0.zone1 = source.lane0.zone1;
        target.lane0.zone2 = source.lane0.zone2;
        target.lane1.zone1 = source.lane1.zone1;
        target.lane1.zone2 = source.lane1.zone2;
        target.lane2.zone1 = source.lane2.zone1;
        target.lane2.zone2 = source.lane2.zone2;
    }

    public static GameSnapshot CreateFromGameBoard(GameBoard gameBoard)
    {
        var snapshot = GetSnapshot();

        snapshot.clientToBoardSide[gameBoard.Player0ClientId] = 0;
        snapshot.clientToBoardSide[gameBoard.Player1ClientId] = 1;
        foreach (var clientId in new ulong[] { gameBoard.Player0ClientId, gameBoard.Player1ClientId })
        {
            var playerState = PlayerManager.Instance.GetPlayerById(clientId).PlayerState;

            PlayerSnapshot psnap = GetPlayerSnapshot();

            
            psnap.hand.AddRange(WrapCardDataList(playerState.hand));
            psnap.grave.AddRange(WrapCardDataList(GameBoard.Instance.GetGraveForClient(clientId)));
            psnap.deck.AddRange(WrapCardDataList(playerState.deck));


            var boardState = gameBoard.GetBoardForClient(clientId);


            var battleBoard = ConvertBoardToBattle(boardState);

            CopyBoardState(psnap.board, battleBoard);

            psnap.cardsDrawnNext = gameBoard.GetCardsDrawnNextForClient(clientId);

            snapshot.playerSnapshots[clientId] = psnap;


        }

        
        return snapshot;
    }

    /// For Testing

    public static GameSnapshot CreateFromGameBoardData(GameBoardData data)
    {
        var snapshot = GetSnapshot();

        snapshot.clientToBoardSide[data.Player0ClientId] = 0;
        snapshot.clientToBoardSide[data.Player1ClientId] = 1;

        var p0 = GetPlayerSnapshot();
        p0.hand.AddRange(WrapCardDataList(data.Player0Hand));
        p0.grave.AddRange(WrapCardDataList(data.Player0Grave));
        p0.deck.AddRange(WrapCardDataList(data.Player0Deck));
        CopyBoardState(p0.board, ConvertBoardToBattle(data.Player0Board));
        p0.damageTaken = 0;
        p0.cardsDrawnNext = 3;

        var p1 = GetPlayerSnapshot();
        p1.hand.AddRange(WrapCardDataList(data.Player1Hand));
        p1.grave.AddRange(WrapCardDataList(data.Player1Grave));
        p1.deck.AddRange(WrapCardDataList(data.Player1Deck));
        CopyBoardState(p1.board, ConvertBoardToBattle(data.Player1Board));
        p1.damageTaken = 0;
        p1.cardsDrawnNext = 3;

        snapshot.playerSnapshots[data.Player0ClientId] = p0;
        snapshot.playerSnapshots[data.Player1ClientId] = p1;

        return snapshot;
    }

    public static List<BattleCardInstance> WrapCardDataList(NetworkList<CardData> cardList)
    {
        var wrappedList = new List<BattleCardInstance>(cardList.Count);
        foreach (var card in cardList)
        {
            wrappedList.Add(new BattleCardInstance(card));
        }
        return wrappedList;
    }

    private static PlayerBoardBattleState ConvertBoardToBattle(PlayerBoardState pbState)
    {
        PlayerBoardBattleState battleBoard = new PlayerBoardBattleState();

        BattleCardInstance? ConvertZone(ZoneState z) => z.hasCard ? new BattleCardInstance(z.card) : (BattleCardInstance?)null;

        battleBoard.lane0.zone1 = ConvertZone(pbState.lane0.zone1);
        battleBoard.lane0.zone2 = ConvertZone(pbState.lane0.zone2);
        battleBoard.lane1.zone1 = ConvertZone(pbState.lane1.zone1);
        battleBoard.lane1.zone2 = ConvertZone(pbState.lane1.zone2);
        battleBoard.lane2.zone1 = ConvertZone(pbState.lane2.zone1);
        battleBoard.lane2.zone2 = ConvertZone(pbState.lane2.zone2);

        return battleBoard;
    }

    internal static bool CompareSnapshots(GameSnapshot clientSnapshot, GameSnapshot serverSnapshot)
    {
        // TODO: Implement actual snapshot comparison logic
        return true;
    }
}

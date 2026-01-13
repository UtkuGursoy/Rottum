using System.Collections.Generic;


public static class ClientSnapshotFactory
{
    public static ClientGameSnapshot CreateFromGameBoard(PlayerState localPlayerState)
    {

        var gameBoard = GameBoard.Instance;
        ulong localClientId = localPlayerState.clientID.Value;

        // Local player snapshot (full info)
        PlayerSnapshot localPlayerSnapshot = new PlayerSnapshot
        {
            hand = SnapshotFactory.WrapCardDataList(localPlayerState.hand),
            deck = SnapshotFactory.WrapCardDataList(localPlayerState.deck),
            grave = SnapshotFactory.WrapCardDataList(gameBoard.GetGraveForClient(localClientId)),
            board = ConvertBoardToBattle(localPlayerState.tempBoardState ?? gameBoard.GetBoardForClient(localClientId)),
            cardsDrawnNext = gameBoard.GetCardsDrawnNextForClient(localClientId),
            damageTaken = 0
        };

        // Opponent snapshot (limited info)
        var opponentBoardState = gameBoard.GetBoardForClient(localClientId,true);
        var opponentGrave = gameBoard.GetGraveForClient(localClientId,true);
        int opponentMatchScore = gameBoard.GetMatchScoreForClient(localClientId,true);
        int opponentCardsDrawnNext = gameBoard.GetCardsDrawnNextForClient(localClientId,true);

        OpponentSnapshot opponentSnapshot = new OpponentSnapshot
        {
            board = ConvertBoardToBattle(opponentBoardState),
            grave = SnapshotFactory.WrapCardDataList(opponentGrave),
            matchScore = opponentMatchScore,
            cardsDrawnNext = opponentCardsDrawnNext,
            damageTaken = 0 
        };

        return new ClientGameSnapshot
        {
            localPlayerSnapshot = localPlayerSnapshot,
            opponentSnapshot = opponentSnapshot,
        };
    }

    private static PlayerBoardBattleState ConvertBoardToBattle(PlayerBoardState boardState)
    {
        PlayerBoardBattleState battleState = new PlayerBoardBattleState();

        BattleCardInstance ConvertZone(ZoneState zone)
        {
            if (zone.hasCard && zone.card != null)
            {
                return new BattleCardInstance(zone.card);
            }
            return null;
        }

        battleState.lane0.zone1 = ConvertZone(boardState.lane0.zone1);
        battleState.lane0.zone2 = ConvertZone(boardState.lane0.zone2);
        battleState.lane1.zone1 = ConvertZone(boardState.lane1.zone1);
        battleState.lane1.zone2 = ConvertZone(boardState.lane1.zone2);
        battleState.lane2.zone1 = ConvertZone(boardState.lane2.zone1);
        battleState.lane2.zone2 = ConvertZone(boardState.lane2.zone2);

        return battleState;
    }
}

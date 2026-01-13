using System;
using System.Collections.Generic;
using System.Linq;

public static class SnapshotHasher
{
    public static int ComputeClientHash(ClientGameSnapshot snapshot)
    {
        if (snapshot == null) return 0;

        int hash = 17;

        // Hash local player snapshot (full)
        hash = hash * 31 + ComputePlayerSnapshotHash(snapshot.localPlayerSnapshot);

        // Hash opponent snapshot (limited)
        if (snapshot.opponentSnapshot != null)
        {
            hash = hash * 31 + ComputeBoardHash(snapshot.opponentSnapshot.board);
            hash = hash * 31 + OrderIndependentListHash(snapshot.opponentSnapshot.grave);
            hash = hash * 31 + snapshot.opponentSnapshot.damageTaken.GetHashCode();
            hash = hash * 31 + snapshot.opponentSnapshot.matchScore.GetHashCode();
            hash = hash * 31 + snapshot.opponentSnapshot.cardsDrawnNext.GetHashCode();
        }


        // Add other game-wide info hashing if added to ClientGameSnapshot

        return hash;
    }

    private static int ComputePlayerSnapshotHash(PlayerSnapshot snapshot)
    {
        if (snapshot == null) return 0;

        int hash = 17;
        hash = hash * 31 + OrderIndependentListHash(snapshot.hand);
        hash = hash * 31 + OrderIndependentListHash(snapshot.deck);
        hash = hash * 31 + OrderIndependentListHash(snapshot.grave);
        hash = hash * 31 + ComputeBoardHash(snapshot.board);
        hash = hash * 31 + snapshot.damageTaken.GetHashCode();
        hash = hash * 31 + snapshot.cardsDrawnNext.GetHashCode();
        hash = hash * 31 + snapshot.matchScore.GetHashCode();

        return hash;
    }

    private static int OrderIndependentListHash(List<BattleCardInstance> cards)
    {
        if (cards == null) return 0;

        unchecked
        {
            int hash = 0;
            foreach (var card in cards)
            {
                hash += ComputeBattleCardHash(card);
            }
            return hash;
        }
    }

    private static int ComputeBattleCardHash(BattleCardInstance card)
    {
        if (card == null || card.cardData.Equals(default)) return 0;

        unchecked
        {
            int hash = 17;
            hash = hash * 31 + card.cardData.instanceID.GetHashCode();
            hash = hash * 31 + card.cardData.attack.GetHashCode();
            hash = hash * 31 + card.cardData.health.GetHashCode();
            return hash;
        }
    }

    private static int ComputeBoardHash(PlayerBoardBattleState board)
    {
        if (board == null) return 0;

        unchecked
        {
            int hash = 17;
            for (int i = 0; i < board.LaneCount(); i++)
            {
                hash = hash * 31 + ComputeLaneHash(board.GetLane(i));
            }
            return hash;
        }
    }

    private static int ComputeLaneHash(LaneBattleState lane)
    {
        if (lane == null) return 0;

        unchecked
        {
            int hash = 17;
            hash = hash * 31 + ComputeBattleCardHash(lane.zone1);
            hash = hash * 31 + ComputeBattleCardHash(lane.zone2);
            return hash;
        }
    }

    public static int ComputeServerForClientHash(GameSnapshot snapshot, ulong clientID)
    {
        if (snapshot == null) return 0;
        if (snapshot.playerSnapshots == null || !snapshot.playerSnapshots.ContainsKey(clientID)) return 0;

        // Get local player snapshot (full info)
        var localPlayerSnapshot = snapshot.playerSnapshots[clientID];

        // Find opponent(s) — assuming 2-player game
        ulong opponentID = 0;
        foreach (var id in snapshot.playerSnapshots.Keys)
        {
            if (id != clientID)
            {
                opponentID = id;
                break;
            }
        }

        OpponentSnapshot opponentSnapshot = null;

        if (opponentID != 0 && snapshot.playerSnapshots.TryGetValue(opponentID, out var opponentFullSnapshot))
        {
            opponentSnapshot = BuildOpponentSnapshot(opponentFullSnapshot);
        }

        // Use clientToBoardSide dictionary directly, or empty if null
        var clientToBoardSide = snapshot.clientToBoardSide ?? new Dictionary<ulong, int>();

        // Build the client snapshot with filtered opponent info
        ClientGameSnapshot clientSnapshot = new ClientGameSnapshot()
        {
            localPlayerSnapshot = localPlayerSnapshot,
            opponentSnapshot = opponentSnapshot,
        };

        // Compute and return the hash of the client-visible snapshot
        return SnapshotHasher.ComputeClientHash(clientSnapshot);
    }


    private static OpponentSnapshot BuildOpponentSnapshot(PlayerSnapshot opponentFull)
    {
        if (opponentFull == null) return null;

        return new OpponentSnapshot
        {
            board = opponentFull.board,
            damageTaken = opponentFull.damageTaken,
            grave = opponentFull.grave != null ? new List<BattleCardInstance>(opponentFull.grave) : new List<BattleCardInstance>(),
            matchScore = opponentFull.matchScore,
            cardsDrawnNext = opponentFull.cardsDrawnNext,
        };
    }

}


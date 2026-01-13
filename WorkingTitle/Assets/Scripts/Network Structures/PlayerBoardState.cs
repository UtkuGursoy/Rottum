using Unity.Netcode;
using Unity;
using System;
using System.Collections.Generic;
using Unity.Collections;


[Serializable]
public struct PlayerBoardState : INetworkSerializable
{
    public LaneState lane0;
    public LaneState lane1;
    public LaneState lane2;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        lane0.NetworkSerialize(serializer);
        lane1.NetworkSerialize(serializer);
        lane2.NetworkSerialize(serializer);
    }

    public override string ToString()
    {
        return $"PlayerBoardState:\n" +
            $"  Lane 0: {lane0}\n" +
            $"  Lane 1: {lane1}\n" +
            $"  Lane 2: {lane2}";
    }
    public static IEnumerable<ZoneState> GetAllZones(PlayerBoardState boardState)
    {
        yield return boardState.lane0.zone1; //Index 0
        yield return boardState.lane0.zone2; //Index 1
        yield return boardState.lane1.zone1; //Index 2
        yield return boardState.lane1.zone2; //Index 3
        yield return boardState.lane2.zone1; //Index 4
        yield return boardState.lane2.zone2; //Index 5
    }
    public static bool IsCardOnBoard(CardData card, PlayerBoardState board)
    {
        foreach (var zone in PlayerBoardState.GetAllZones(board))
        {
            if (zone.hasCard && zone.card == card)
                return true;
        }
        return false;
    }
        
     public static bool IsCardIdOnBoard(FixedString64Bytes cardID, PlayerBoardState board)
        {
            foreach (var zone in PlayerBoardState.GetAllZones(board))
            {
                if (zone.hasCard && zone.card.instanceID.Equals(cardID))
                    return true;
            }
            return false;
        }
}

using System.Collections.Generic;
using Unity.Collections;
using System;
using Unity.Netcode;

[System.Serializable]
public class GameSnapshot
{
    public Dictionary<ulong, PlayerSnapshot> playerSnapshots;
    public Dictionary<ulong, int> clientToBoardSide; // 0 or 1

    public void Recycle()
    {
        foreach (var kvp in playerSnapshots)
        {
            SnapshotFactory.RecyclePlayerSnapshot(kvp.Value);
        }
        playerSnapshots.Clear();
        clientToBoardSide.Clear();
        SnapshotFactory.Recycle(this);
    }
}



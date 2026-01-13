using System;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

[Serializable]
public struct DeckEffectData : INetworkSerializable
{
    public string EffectID;
    public string Label;
    public string Description;

    public bool RequiresTargetSelection;

    public int TargetSelectionAmount;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref EffectID);
        serializer.SerializeValue(ref Label);
        serializer.SerializeValue(ref Description);
        serializer.SerializeValue(ref RequiresTargetSelection);
        serializer.SerializeValue(ref TargetSelectionAmount);
    }
}

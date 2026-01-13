using Unity.Netcode;
using System;

public struct ZoneState : INetworkSerializable, IEquatable<ZoneState>
{
    public CardData card;
    public bool hasCard;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref hasCard);
        if (hasCard)
        {
            serializer.SerializeValue(ref card);
        }
    }

    public bool Equals(ZoneState other)
    {
        return hasCard == other.hasCard && card.Equals(other.card);
    }

    public override bool Equals(object obj)
    {
        return obj is ZoneState other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(hasCard, card);
    }

    public override string ToString()
    {
        return hasCard ? $"Card: {card}" : "Empty";
    }
}

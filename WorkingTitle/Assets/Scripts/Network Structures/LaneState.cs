using System;
using Unity.Netcode;
using System.Collections.Generic;


public struct LaneState : INetworkSerializable, IEquatable<LaneState>
{
    public ZoneState zone1;
    public ZoneState zone2;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        zone1.NetworkSerialize(serializer);
        zone2.NetworkSerialize(serializer);
    }

    public bool Equals(LaneState other)
    {
        return zone1.Equals(other.zone1) && zone2.Equals(other.zone2);
    }

    public override bool Equals(object obj)
    {
        return obj is LaneState other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(zone1, zone2);
    }

    public override string ToString()
    {
        return $"[Zone1: {zone1}, Zone2: {zone2}]";
    }
}

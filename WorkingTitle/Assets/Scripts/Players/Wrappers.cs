using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Collections;

[Serializable]
public struct FixedStringListWrapper : INetworkSerializable
{
    public List<FixedString128Bytes> Items;

    public int Count => Items?.Count ?? 0;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        int count = Items == null ? 0 : Items.Count;
        serializer.SerializeValue(ref count);

        if (serializer.IsReader)
        {
            Items = new List<FixedString128Bytes>(count);
            for (int i = 0; i < count; i++)
            {
                FixedString128Bytes str = new FixedString128Bytes();
                serializer.SerializeValue(ref str);
                Items.Add(str);
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                var str = Items[i];
                serializer.SerializeValue(ref str);
            }
        }
    }

    public FixedStringListWrapper(List<string> stringList)
    {
        Items = new List<FixedString128Bytes>(stringList.Count);
        foreach (var str in stringList)
        {
            Items.Add(new FixedString128Bytes(str));
        }
    }


}

public struct TagScore : INetworkSerializable
{
    public MonsterCard.Tag Tag;
    public float Score;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Tag);
        serializer.SerializeValue(ref Score);
    }
}

public struct ListWrapper<T> : INetworkSerializable where T : unmanaged, INetworkSerializable
{
    public List<T> Items;

    public int Count => Items?.Count ?? 0;

    public void NetworkSerialize<U>(BufferSerializer<U> serializer) where U : IReaderWriter
    {
        int count = Items?.Count ?? 0;
        serializer.SerializeValue(ref count);

        if (serializer.IsReader)
        {
            Items = new List<T>(count);
            for (int i = 0; i < count; i++)
            {
                T item = default;
                serializer.SerializeValue(ref item);
                Items.Add(item);
            }
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                var item = Items[i];
                serializer.SerializeValue(ref item);
            }
        }
    }
}

public struct MonsterTagScore : INetworkSerializable
{
    public MonsterCard.Tag Tag;
    public float Score;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Tag);
        serializer.SerializeValue(ref Score);
    }
}

public struct SpellEffectScore : INetworkSerializable
{
    public SpellCard.SpellEffect Effect;
    public float Score;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Effect);
        serializer.SerializeValue(ref Score);
    }
}
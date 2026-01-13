using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct BuffRange
{
    public int MinValue;
    public int MaxValue;

    public BuffRange(int min, int max)
    {
        MinValue = min;
        MaxValue = max;
    }

    public int GetRandomBuff()
    {
        return UnityEngine.Random.Range(MinValue, MaxValue + 1); // inclusive
    }

    public override string ToString()
    {
        return $"[{MinValue}, {MaxValue}]";
    }
}

/// <summary>
/// Static helper for retrieving buff ranges based on sentiment scores.
/// </summary>
public static class BuffRangeHelper
{
    private static readonly Dictionary<int, BuffRange> MonsterSentimentBuffMap = new Dictionary<int, BuffRange>
    {
        { 1, new BuffRange(-6, -1) },
        { 2, new BuffRange(-4, -1) },
        { 3, new BuffRange(-3, 0) },
        { 4, new BuffRange(-2, 1) },
        { 5, new BuffRange(-1, 3) },
        { 6, new BuffRange(1, 4) },
        { 7, new BuffRange(2, 4) },
        { 8, new BuffRange(2, 6) },
        { 9, new BuffRange(3, 7) },
        { 10, new BuffRange(4, 8) },
    };

    private static readonly Dictionary<int, BuffRange> SpellSentimentBuffMap = new Dictionary<int, BuffRange>
    {
        { 1, new BuffRange(-4, -1) },
        { 2, new BuffRange(-3, -1) },
        { 3, new BuffRange(-2, 0) },
        { 4, new BuffRange(-1, 0) },
        { 5, new BuffRange(-1, 1) },
        { 6, new BuffRange(0, 2) },
        { 7, new BuffRange(1, 2) },
        { 8, new BuffRange(2, 3) },
        { 9, new BuffRange(2, 4) },
        { 10, new BuffRange(3, 5) },
    };

    public static BuffRange GetMonsterBuffRange(int sentimentScore)
    {
        if (MonsterSentimentBuffMap.TryGetValue(sentimentScore, out var range))
        {
            return range;
        }
        Debug.LogWarning($"[BuffRangeHelper] Invalid sentiment score for monster: {sentimentScore}");
        return new BuffRange(0, 0);
    }

    public static BuffRange GetSpellBuffRange(int sentimentScore)
    {
        if (SpellSentimentBuffMap.TryGetValue(sentimentScore, out var range))
        {
            return range;
        }
        Debug.LogWarning($"[BuffRangeHelper] Invalid sentiment score for spell: {sentimentScore}");
        return new BuffRange(0, 0);
    }
}
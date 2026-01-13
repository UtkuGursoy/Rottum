using System;
using Unity.Collections;
using Unity.Netcode;
using System.Collections.Generic;

#if UNITY_EDITOR
using Unity.Services.Multiplay.Authoring.Core.MultiplayApi;
#endif
using System.Reflection;
using UnityEngine;


public enum ActionType
{

    BuffApplied,
    ShieldApplied,
    SpellFizzled,
    SpellDamagedMonster,
    Death,
    SpellToGrave,
    SpellDamagesPlayer,
    MonsterAttackedMonsterResult,
    MonsterAttackedDirectDamage,
    ShieldChargeUsed,
    ShieldDepleted,
    DrawsModified,
    AmbushDestroyedMonster,
    DamageEvaded,
    OverkillDamage,
    CleaveDamage,
    MonsterEnraged,
    SanctuaryBuffApplied,
    SpellsBuffed,
    AssassinDestroyedMonster,
    HarbingerDamagesOpponent,
    SpellDestroyed,
    DamageReduced,
    AttackDirectDeclared,
    AttackMonsterDeclared,
    NerfApplied,
    PlayerHealed,
    ThornsDamage,
    DeathburstDamage,
    MonsterSummoned,
    TokenSummoned,
    AttackModified,
    MonsterHealthIncrease,

}


[Serializable]
public struct ActionLogEntry : INetworkSerializable, IEquatable<ActionLogEntry>
{
    public ActionType actionType;

    public FixedString64Bytes sourceCardID;
    public FixedString64Bytes targetCardID;

    public ulong sourcePlayerID;

    public ulong targetPlayerID;

    public FixedString4096Bytes message; // for fallback/debug

    public FixedString64Bytes sourceLocation;
    public int value; // damage/heal/draw amount/etc

    public int sourceZoneIndex;
    public int sourceLaneIndex;

    public int targetZoneIndex;

    public int targetLaneIndex;

    public int sourceHPBefore;
    public int sourceHPAfter;

    public int sourceATKBefore;
    public int sourceATKAfter;

    public int targetHPBefore;
    public int targetHPAfter;

    public int targetATKBefore;
    public int targetATKAfter;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref actionType);
        serializer.SerializeValue(ref sourceCardID);
        serializer.SerializeValue(ref targetCardID);
        serializer.SerializeValue(ref message);
        serializer.SerializeValue(ref value);

        // Source stats
        serializer.SerializeValue(ref sourceHPBefore);
        serializer.SerializeValue(ref sourceHPAfter);
        serializer.SerializeValue(ref sourceATKBefore);
        serializer.SerializeValue(ref sourceATKAfter);
        serializer.SerializeValue(ref sourcePlayerID);
        serializer.SerializeValue(ref sourceZoneIndex);
        serializer.SerializeValue(ref sourceLaneIndex);

        // Target stats
        serializer.SerializeValue(ref targetPlayerID);
        serializer.SerializeValue(ref targetHPBefore);
        serializer.SerializeValue(ref targetHPAfter);
        serializer.SerializeValue(ref targetATKBefore);
        serializer.SerializeValue(ref targetATKAfter);
        serializer.SerializeValue(ref targetZoneIndex);
        serializer.SerializeValue(ref targetLaneIndex);
    }
    public bool Equals(ActionLogEntry other)
    {
        return actionType == other.actionType &&
            sourceCardID.Equals(other.sourceCardID) &&
            targetCardID.Equals(other.targetCardID) &&
            message.Equals(other.message) &&
            value == other.value &&
            targetHPBefore == other.targetHPBefore &&
            targetHPAfter == other.targetHPAfter;
    }

    public override bool Equals(object obj)
    {
        return obj is ActionLogEntry other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(actionType, sourceCardID, targetCardID, message, value, targetHPBefore, targetHPAfter);
    }

    public static void DumpActionLog()
    {
        var actionLog = GameBoard.Instance.actionLog;
        var s = "";
        if (actionLog == null || actionLog.Count == 0)
        {
            Debug.Log("Action log is empty.");
            return;
        }

        s += $"--- Dumping Action Log ({actionLog.Count} entries) ---\n";

        int index = 0;
        foreach (var entry in actionLog)
        {
            s += $"--- Entry #{index++} ---\n";
            s += DumpActionLogEntry(entry) + "\n";
        }

        s += "--- End of Action Log ---";
        Debug.Log(s);
    }

    private static string DumpActionLogEntry(ActionLogEntry entry)
    {
        var fields = typeof(ActionLogEntry).GetFields(BindingFlags.Public | BindingFlags.Instance);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (var field in fields)
        {
            object value = field.GetValue(entry);
            sb.AppendLine($"{field.Name}: {value}");
        }

        return sb.ToString();
    }

}


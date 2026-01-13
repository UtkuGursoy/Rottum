using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Static phase validation system used across the whole game session.
/// </summary>
public static class PhaseManager
{
    private static readonly Dictionary<string, Dictionary<ulong, bool>> phaseValidations = new();

    /// <summary>
    /// Mark a client as validated for the given phase. AI players are validated automatically.
    /// </summary>
    public static void MarkValidated(string phaseName, ulong clientId)
    {
        if (!phaseValidations.ContainsKey(phaseName))
        {
            phaseValidations[phaseName] = new Dictionary<ulong, bool>();
        }

        phaseValidations[phaseName][clientId] = true;

        /// If AI Exists, validate them
        if (PlayerManager.Instance.AIExists())
        {
            var aiPlayer = PlayerManager.Instance.GetAIPlayer();
            phaseValidations[phaseName][aiPlayer.clientID] = true;
        }
    }

    /// <summary>
    /// Returns true if all required players (including AI) have validated the given phase.
    /// </summary>
    public static bool IsFullyValidated(string phaseName)
    {
        if (!phaseValidations.ContainsKey(phaseName))
            return false;

        var allClientIds = PlayerManager.Instance.AllPlayers.Select(p => p.clientID);
        return allClientIds.All(id => phaseValidations[phaseName].ContainsKey(id) && phaseValidations[phaseName][id]);
    }

    /// <summary>
    /// Clear validation state for a specific phase.
    /// </summary>
    public static void ClearPhase(string phaseName)
    {
        phaseValidations.Remove(phaseName);
    }

    /// <summary>
    /// Clear all phase validation data (e.g., end of game or match).
    /// </summary>
    public static void ClearAll()
    {
        phaseValidations.Clear();
    }
}

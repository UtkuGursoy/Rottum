using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEditor;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    private List<PlayerControllerBase> allPlayers = new List<PlayerControllerBase>();

    public bool TwoPlayersConnected { get; private set; } = false;

    // Local human player controller
    public HumanPlayerController LocalHumanPlayer { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("Multiple PlayerManager instances detected!");
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RegisterPlayer(PlayerState playerState)
    {

        ///Doing a PlayerCheck

        if (!playerStateExists(playerState))
        {
            Debug.Log("Determined that player needs to be added to this PlayerManager");
            PlayerControllerBase player;

            if (playerState.isHumanNetworkInstantiation)
            {
                player = new HumanPlayerController(playerState);
            }
            else
            {
                player = new AIPlayerController(playerState);
                playerState.isAIPlayer.Value = true;
                playerState.clientID.Value = 1;
            }

            allPlayers.Add(player);
            PrintPlayerSummary();

            // Set flag if 2 players are present
            if (allPlayers.Count == 2)
            {
                if (NetworkManager.Singleton.IsServer)
                {
                    AssignPlayerRolesIfReady();
                }
                TwoPlayersConnected = true;
                Debug.Log("PlayerManager: Two players connected");
            }


        }
    }


    public void setLocalHumanPlayer(HumanPlayerController player)
    {
        LocalHumanPlayer = player;
    }

    public void UnregisterPlayer(PlayerControllerBase player)
    {
        if (allPlayers.Contains(player))
        {
            allPlayers.Remove(player);
            Debug.Log($"PlayerManager: Unregistered player with clientId={player.clientID}");

            if (LocalHumanPlayer == player)
            {
                LocalHumanPlayer = null;
                Debug.Log("PlayerManager: LocalHumanPlayer cleared");
            }
        }
    }

    public void makeMoveFromUI(int landeIndex, FixedString64Bytes cardToPlayID)
    {
        if (LocalHumanPlayer != null)
        {
            LocalHumanPlayer.PlayCard(cardToPlayID, landeIndex);
        }
        else
        {
            Debug.LogError("PlayerManager: LocalHumanPlayer is null. Cannot process UI move.");
        }
    }

    public IReadOnlyList<PlayerControllerBase> AllPlayers => allPlayers.AsReadOnly();

    public bool AreAllClassesSelected()
    {
        return allPlayers.All(p => p.PlayerState.playerClass.Value != CardBase.CardClass.Neutral);
    }

    public bool DoAllPlayersHaveFullDecks()
    {
        return allPlayers.All(p => p.PlayerState.deck != null && p.PlayerState.deck.Count == 20);
    }

    public bool PlayerExists(ulong clientId)
    {
        return allPlayers.Any(p => p.clientID == clientId);
    }

    public bool AreAllPlayersSubmitted(IEnumerable<ulong> submittedPlayerIds)
    {
        var allPlayerIds = allPlayers.Select(p => p.clientID);
        return allPlayerIds.All(id => submittedPlayerIds.Contains(id));
    }

    public bool AIExists()
    {
        return allPlayers.Any(p => p.PlayerState.isAIPlayer.Value);
    }

    public AIPlayerController GetAIPlayer()
    {
        return allPlayers
            .OfType<AIPlayerController>()                 // Filter to AIPlayerController only
            .FirstOrDefault(p => p.PlayerState.isAIPlayer.Value);
    }

    public (ulong clientId1, ulong clientId2) GetTwoPlayerClientIds()
    {
        if (allPlayers.Count < 2)
            throw new InvalidOperationException("Less than two players registered.");

        return (allPlayers[0].clientID, allPlayers[1].clientID);
    }

    public PlayerControllerBase GetPlayerById(ulong clientId)
    {
        return allPlayers.FirstOrDefault(p => p.clientID == clientId);
    }

    private bool playerStateExists(PlayerState ps)
    {
        return allPlayers.Any(p => p.PlayerState == ps);
    }

    public void AssignPlayerRolesIfReady()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (allPlayers.Count != 2) return;

        var sorted = allPlayers.OrderBy(p => p.PlayerState.OwnerClientId).ToList();

        sorted[0].PlayerState.isPlayer0.Value = true;
        sorted[1].PlayerState.isPlayer0.Value = false;
    }


    public void PrintPlayerSummary()
    {
        string message = "=== Player Summary ===\n";

        foreach (var player in allPlayers)
        {
            message += $"PlayerID={player.clientID} | " +
                       $"IsAI={player.PlayerState.isAIPlayer.Value} | " +
                       $"IsOwner={player.PlayerState.IsOwner} | " +
                       $"IsClient={player.PlayerState.IsClient} | " +
                       $"IsServer={player.PlayerState.IsServer}\n";
        }

        message += "========================";

        Debug.Log(message);
    }


}

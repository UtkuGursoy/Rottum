using UnityEngine;
using System.Collections;
using Unity.Netcode;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using Unity.Collections;
using System.Linq;
using Unity.VisualScripting;

#if UNITY_EDITOR
using Unity.Services.Multiplay.Authoring.Core.MultiplayApi;
using UnityEditor;
#endif

/// <summary>
/// Server File
/// </summary>
public class GameManager : NetworkBehaviour
{

    public static GameManager Instance { get; private set; }

    public ActionLogEntry actionLog;

    public GameObject PlayerPrefab; // Must have NetworkObject + PlayerState

    private Dictionary<ulong, PlayerBoardState> submittedBoards;
    public GameSnapshot serverSnapshot;

    private Dictionary<ulong, bool> clientSnapshotValidation = new Dictionary<ulong, bool>();

    public enum GameMode
    {
        None,
        VsAI,
        VsHumanHost,
        VsHumanGuest
    }


    public GameMode currentGameMode = GameMode.None;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }


        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        submittedBoards = new Dictionary<ulong, PlayerBoardState>();

        /// Subscribe to Client Events
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        /// Spawn the first player
        SpawnPlayerStates();
    }
    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"Client connected: {clientId}");
        if (clientId == NetworkManager.ServerClientId)
        {
            Debug.Log("Host player already spawned, skipping spawn.");
            return;
        }

        // Instantiate your player prefab (which has NetworkObject & PlayerState)
        GameObject playerObj = Instantiate(PlayerPrefab);

        // Spawn and assign ownership to the connected client
        playerObj.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        // Optionally store references, initialize, etc.
    }



    private void SpawnPlayerStates()
    {
        var playerObj = Instantiate(PlayerPrefab);
        playerObj.GetComponent<NetworkObject>().SpawnAsPlayerObject(NetworkManager.ServerClientId); // spawn as owned by server or client accordingly
    }


    [ServerRpc(RequireOwnership = false)]
    public void HandlePlayerStateSpawnedServerRpc(ulong playerStateId)
    {
        var ps = NetworkManager.Singleton.SpawnManager.SpawnedObjects[playerStateId].GetComponent<PlayerState>();
        if (!IsServer) return;

        if (ps.isAIPlayer.Value)
        {
            if (PlayerManager.Instance.TwoPlayersConnected)
            {
                var (client1, client2) = PlayerManager.Instance.GetTwoPlayerClientIds();
                GameBoard.Instance.Initialize(client1, client2);
                var aiPlayer = PlayerManager.Instance.GetAIPlayer();
                aiPlayer.ChooseClass(CardBase.CardClass.Neutral);
                aiPlayer.ChooseDeck();
                NetworkManager.Singleton.SceneManager.LoadScene("ClassSelection", LoadSceneMode.Single);
            }
            return;
        }


        switch (currentGameMode)
        {
            case GameMode.VsAI:

                SpawnAIPlayerState();
                break;
            default:
                if (PlayerManager.Instance.TwoPlayersConnected)
                {
                    NotifyAllClientsToStartClassSelection();
                }
                Debug.Log("Waiting for another player");
                break;
        }
    }

    public void SpawnAIPlayerState()
    {
        var aiNetworkObject = Instantiate(PlayerPrefab);
        var aiPlayerState = aiNetworkObject.GetComponent<PlayerState>();

        aiPlayerState.isHumanNetworkInstantiation = false;

        aiNetworkObject.GetComponent<NetworkObject>().Spawn(true); // Spawn on server as owned by server

    }

    public void PlayVsAI()
    {
        currentGameMode = GameMode.VsAI;
        NetworkStarter.Instance.StartHost();

    }

    public void PlayVsHumanHost()
    {

        currentGameMode = GameMode.VsHumanHost;
        NetworkStarter.Instance.StartHost();
    }

    public void PlayVsHumanGuest()
    {
        currentGameMode = GameMode.VsHumanGuest;
        NetworkStarter.Instance.StartClient();

    }

    private void NotifyAllClientsToStartClassSelection()
    {
        Debug.Log("Attempting to communicate with all players");
        var (client1, client2) = PlayerManager.Instance.GetTwoPlayerClientIds();
        GameBoard.Instance.Initialize(client1, client2);
        foreach (var player in PlayerManager.Instance.AllPlayers)
        NetworkManager.Singleton.SceneManager.LoadScene("ClassSelection", LoadSceneMode.Single);
    }



    [ServerRpc(RequireOwnership = false)]
    public void ToDeckSelectionServerRpc(ulong clientID)
    {
        if (!IsServer) return;

        if (!PlayerManager.Instance.AreAllClassesSelected())
        {
            Debug.LogWarning("Not all players have selected a valid class!");
            return;
        }

        PhaseManager.MarkValidated("ToDeckSelection", clientID);

        if (PhaseManager.IsFullyValidated("ToDeckSelection"))
        {
            NetworkManager.Singleton.SceneManager.LoadScene("DeckSelection", LoadSceneMode.Single);
            PhaseManager.ClearPhase("ToDeckSelection");
        }


    }

    [ServerRpc(RequireOwnership = false)]
    public void ToBattleServerRpc(ulong playerID)
    {
        if (!IsServer) return;



        PhaseManager.MarkValidated("ToBattle", playerID);

        // if (!PlayerManager.Instance.DoAllPlayersHaveFullDecks())
        // {
        //     Debug.LogWarning("Not all players have full decks!");
        //     return;
        // }

        if (PhaseManager.IsFullyValidated("ToBattle"))
        {
            NetworkManager.Singleton.SceneManager.LoadScene("Battle", LoadSceneMode.Single);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.battleMusic);


            /// DEAL hands to players
            foreach (var player in PlayerManager.Instance.AllPlayers)
            {
                player.PlayerState.BackupDeckServerRpc();
                DeckUtils.DrawCardsInPlace(player.PlayerState.deck,
                                            GameBoard.Instance.GetGraveForClient(player.PlayerState.clientID.Value),
                                            player.PlayerState.hand,
                                            GameBoard.Instance.GetCardsDrawnNextForClient(player.PlayerState.clientID.Value),
                                            player.PlayerState.clientID.Value);
            }
            PhaseManager.ClearPhase("ToBattle");
        }
    }


    public void DefaultDeck()
    {
        /// Gives a default deck, based on the class selected
        var p_state = PlayerManager.Instance.LocalHumanPlayer.PlayerState;
        Debug.Log($"Setting Player state deck to {p_state.playerClass.Value}");
        p_state.SetDeckServerRpc(p_state.playerClass.Value);

    }

    [ServerRpc(RequireOwnership = false)]
    public void SubmitPlayerBoardServerRpc(PlayerBoardState playerBoardState, ulong senderId, bool recordStats = false)
    {
        if (!IsServer) return;

        if (!PlayerManager.Instance.PlayerExists(senderId))
        {
            Debug.LogWarning($"SubmitPlayerBoardServerRpc: Unknown senderId {senderId}");
            return;
        }

        /// Add check cards were valid
        if (!GameBoard.Instance.validMove(senderId, playerBoardState))
        {
            Debug.Log("INVALID MOVE");
            return;
        }

        submittedBoards[senderId] = playerBoardState;

        if (PlayerManager.Instance.AIExists())
        {
            /// Get AI to send their move in
            var aiPlayer = PlayerManager.Instance.GetAIPlayer();
            submittedBoards[aiPlayer.clientID] = aiPlayer.MakeMove();
        }


        /// If all submitted, generate the outcome
        bool allSubmitted = PlayerManager.Instance.AreAllPlayersSubmitted(submittedBoards.Keys);

        if (allSubmitted)
        {
            if (recordStats) { CardStatsManager.RecordCardsPlayedThisRound(submittedBoards); }

            GameBoard.Instance.UpdateBoard(submittedBoards);
            submittedBoards.Clear();
            DeckUtils.ClearHandsToGrave();

            serverSnapshot = SnapshotFactory.CreateFromGameBoard(GameBoard.Instance);
            FightLogic.GenerateOutcome(serverSnapshot);

        }
    }


    public void generateSnapshotfromActionLog()
    {
        var playerState = PlayerManager.Instance.LocalHumanPlayer.PlayerState;
        playerState.personalSnapshot = ClientSnapshotFactory.CreateFromGameBoard(playerState);
        OpponentSnapshot opponent = playerState.personalSnapshot.opponentSnapshot;

        BalleUIObject.Instance.DisplayOpponentBoard(opponent);

        //RevealOpponentSnapshotBoard(PlayerManager.Instance.LocalHumanPlayer.PlayerState.personalSnapshot);

        //playerState.personalSnapshot.opponentSnapshot.board

        /// Insert Animations etc... TODO, end UP with equivalent board using ONLY the Action Log

    }


    /// <summary>
    /// submitMoves
    /// </summary>

    public void clientReadyToSeeResult(bool recordStats = false)
    {
        generateSnapshotfromActionLog();
        int clientHash = SnapshotHasher.ComputeClientHash(PlayerManager.Instance.LocalHumanPlayer.PlayerState.personalSnapshot);
        var localID = PlayerManager.Instance.LocalHumanPlayer.PlayerState.clientID.Value;

        updateGameBoardWithResultServerRpc(clientHash, localID, recordStats);
    }

    [ServerRpc(RequireOwnership = false)]
    public void updateGameBoardWithResultServerRpc(int clientSnapshotHash, ulong senderId, bool recordStats = false)
    {

        if (!IsServer) return;

        if (!PlayerManager.Instance.PlayerExists(senderId))
        {
            Debug.LogWarning($"SubmitPlayerBoardServerRpc: Unknown senderId {senderId}");
            return;
        }

        // Compute hashes instead of deep compare
        int serverHash = SnapshotHasher.ComputeServerForClientHash(serverSnapshot, senderId);

        if (!recordStats)
        {
            if (clientSnapshotHash != serverHash)
            {
                Debug.LogWarning($"Client {senderId} sent invalid board state. Hash mismatch.");
                ///; WOULD RETURN HERE, BUT TEMPORARILY DISABLED FOR UI REASONS
            }
        }
        PhaseManager.MarkValidated("SnapshotValidation", senderId);

        if(!recordStats)Debug.Log("Valid Move, Waiting for the other Player");

        if (PhaseManager.IsFullyValidated("SnapshotValidation"))
        {
            GameBoard.Instance.ApplySnapshot(serverSnapshot, recordStats);
            SnapshotFactory.Recycle(serverSnapshot);
            clientSnapshotValidation.Clear(); // reset for next round
            if (!recordStats) { ActionLogEntry.DumpActionLog(); }
            PhaseManager.ClearPhase("SnapshotValidation");
        }

    }


    public void testBattle()
    {
        Debug.Log("got into the battlething");

        //if (!IsServer) return;
        //NetworkManager.Singleton.StartServer();
        GameBoard.Instance.Initialize(123, 456,true);
        var testData = TestInstantiation.CreateTestGameBoardData();
        var snapshot = SnapshotFactory.CreateFromGameBoardData(testData);
        FightLogic.GenerateOutcome(snapshot);
        ActionLogEntry.DumpActionLog();
    }

    internal void nextRoundRequest(bool recordStats = false)
    {
        var localID = PlayerManager.Instance.LocalHumanPlayer.PlayerState.clientID.Value;
        GoToNextRoundRequestServerRpc(localID, recordStats);

    }

    [ServerRpc(RequireOwnership = false)]
    public void GoToNextRoundRequestServerRpc(ulong senderId, bool recordStats = false)
    {

        if (!IsServer) return;
        if (!validateID(senderId)) return;

        PhaseManager.MarkValidated("NextTurn", senderId);

        if (!recordStats && PhaseManager.IsFullyValidated("NextTurn") && matchOver())
        {
            incrementWinner();
            if (gameIsWon())
            {
                Debug.Log("Ending Game");
                AudioManager.Instance.PlaySFX(SFXType.Fireworks);
                AudioManager.Instance.PlayMusic(AudioManager.Instance.defaultMusic);
                NetworkManager.Singleton.SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
                return;
            }
            else
            {
                GameBoard.Instance.resetAfterMatch();
                foreach (var player in PlayerManager.Instance.AllPlayers)
                {
                    player.PlayerState.resetAfterMatchInternal();
                }
                deckModPhase();
                /// Send RPC to the client to move screens
            }

            /// Go to the deck Modification stage, someone won
        }

        if (PhaseManager.IsFullyValidated("NextTurn"))
        {
            /// Go to the next turn

            GameBoard.Instance.NextTurn();
            PhaseManager.ClearPhase("NextTurn"); ; // reset for next round
            GameBoard.Instance.actionLog.Clear();
        }


    }

    private bool validateID(ulong senderId)
    {
        if (!PlayerManager.Instance.PlayerExists(senderId))
        {
            Debug.LogWarning($"SubmitPlayerBoardServerRpc: Unknown senderId {senderId}");
            return false;
        }
        return true;
    }

    private bool matchOver()
    {
        /// Returns true if the match is over
        return GameBoard.Instance.player0MatchScore.Value >= 3 || GameBoard.Instance.player1MatchScore.Value >= 3;

    }

    private bool gameIsWon()
    {
        if (GameBoard.Instance.player0SeriesScore.Value >= 3)
        {
            Debug.Log($"Game is over, Player 0 (ClientId: {GameBoard.Instance.Player0ClientId}) has won!");
            return true;
        }

        if (GameBoard.Instance.player1SeriesScore.Value >= 3)
        {
            Debug.Log($"Game is over, Player 1 (ClientId: {GameBoard.Instance.Player1ClientId}) has won!");
            return true;
        }

        return false;
    }

    private void deckModPhase()
    {
        NetworkManager.Singleton.SceneManager.LoadScene("DeckModification", LoadSceneMode.Single);
        AudioManager.Instance.PlayMusic(AudioManager.Instance.defaultMusic);

        foreach (var player in PlayerManager.Instance.AllPlayers)
        {
            if (!player.PlayerState.isAIPlayer.Value && player is HumanPlayerController humanPlayer)
            {

                /// Send their effects to the client

                /// Notify them of their deck options to be presented

                // var effects = DeckEffectManager.Instance.GetRandomEffectData(4);
                // humanPlayer.PlayerState.SendDeckChoiceClientRpc(effects.ToArray(), new ClientRpcParams
                // {
                //     Send = new ClientRpcSendParams
                //     {
                //         TargetClientIds = new[] { player.PlayerState.OwnerClientId }
                //     }
                // });
            }
            else
            {
                /// Apply AI Players Deck Modification
                var ps = player.PlayerState;
                var p2EffectData = DeckEffectManager.Instance.GetRandomEffectData(1)[0];
                var p2Effect = DeckEffectManager.Instance.GetEffectByID(p2EffectData.EffectID);
                if (p2Effect != null)
                {
                    p2Effect.Apply(player.PlayerState, new FixedStringListWrapper());
                    ps.BackupDeckServerRpc();
                }
                else
                {
                    Debug.LogWarning($"Effect with ID '{p2EffectData.EffectID}' not found.");
                }
                PhaseManager.MarkValidated("DeckModificationCommitted", ps.clientID.Value);

            }

        }

    }

    private void incrementWinner()
    {
        // Gives a series score if they won
        ulong winningClientId;

        if (GameBoard.Instance.player0MatchScore.Value >= 3)
        {
            winningClientId = GameBoard.Instance.Player0ClientId;
            GameBoard.Instance.player0SeriesScore.Value++;
        }
        else if (GameBoard.Instance.player1MatchScore.Value >= 3)
        {
            winningClientId = GameBoard.Instance.Player1ClientId;
            GameBoard.Instance.player1SeriesScore.Value++;
        }
        else
        {
            
            throw new InvalidOperationException("No winning client found.");
        }

    }

    /// <summary>
    ///  Run When a Human has submitted their Deck Modification (Deck has already been modified)
    /// </summary>
    /// <param name="clientID"></param>
    public void DeckModificationAppliedHumanValidation(ulong clientID)
    {
        if (!IsServer) return;

        PhaseManager.MarkValidated("DeckModificationCommitted", clientID);
        Debug.Log("Marked as Validated");
        if (PhaseManager.IsFullyValidated("DeckModificationCommitted"))
        {
            Debug.Log("Validated, moving scenes!, waiting for users");
            foreach (var player in PlayerManager.Instance.AllPlayers)
            {
                player.PlayerState.BackupDeck();
            }


            NetworkManager.Singleton.SceneManager.LoadScene("Battle", LoadSceneMode.Single);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.battleMusic);
            PhaseManager.ClearPhase("DeckModificationCommitted");
        }
        Debug.Log("Not Fully Validated, waiting for users");

    }
    
    


}
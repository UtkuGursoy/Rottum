using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using Unity.Collections;
using System.Runtime.ExceptionServices;

#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif

using System.Linq;

public class PlayerState : NetworkBehaviour
{

    public NetworkVariable<ulong> clientID = new NetworkVariable<ulong>();
    public NetworkVariable<CardBase.CardClass> playerClass = new NetworkVariable<CardBase.CardClass>(CardBase.CardClass.Neutral);


    public NetworkVariable<bool> isPlayer0 = new NetworkVariable<bool>(false);

    public NetworkVariable<bool> isAIPlayer = new NetworkVariable<bool>(false);

    /// ONLY used on network instantiation
    public bool isHumanNetworkInstantiation;


    /// Private PlayerState information
    public NetworkList<CardData> deck = new NetworkList<CardData>();

    public NetworkList<CardData> hand = new NetworkList<CardData>();

    public NetworkList<CardData> deckBackup = new NetworkList<CardData>();

    /// Temp Variables

    public PlayerBoardState? tempBoardState = null;

    public ClientGameSnapshot personalSnapshot;


    /// Stats Variables

    public List<CardData> cardsPlayedThisRound = new List<CardData>();

    // Server Variables
    internal bool SuppressSpawnLogic = false;

    public DeckEffectData[] pendingEffectOptions;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        Debug.Log($"[PlayerState]PlayerState spawned. OwnerClientId={OwnerClientId}, IsOwner={IsOwner}, IsServer={IsServer}, IsClient={IsClient}");

        if (IsServer)
        {
            /// If Server, add to their authoritative PlayerManager
            clientID.Value = OwnerClientId;
            PlayerManager.Instance.RegisterPlayer(this);
            Debug.Log("[PlayerState]Invoked the event, AS SERVER");
            GameManager.Instance.HandlePlayerStateSpawnedServerRpc(NetworkObjectId);
        }

        if (IsOwner && isHumanNetworkInstantiation)
        {
            /// If Local Player, set their LocalHumanPlayer

            var humanPlayer = new HumanPlayerController(this);
            PlayerManager.Instance.RegisterPlayer(this);
            PlayerManager.Instance.setLocalHumanPlayer(humanPlayer);
            DontDestroyOnLoad(gameObject);
        }

        Debug.Log($"OnNetworkSpawn - IsLocalPlayer={IsLocalPlayer}, IsOwner={IsOwner}");


    }

    private void Awake()
    {
        // Re-assign LocalInstance if this is the local player's PlayerState

    }

    public override void OnNetworkDespawn()
    {

    }


    public void ChooseClass(CardBase.CardClass chosenClass)
    {
        if (!IsOwner) return; //Only the owner can request class change
        SubmitClassServerRpc(chosenClass);

    }


    [ServerRpc(RequireOwnership = false)]
    public void SetDeckServerRpc(CardBase.CardClass cardClass)
    {
        if (!IsServer) return;
        List<CardData> newDeck = DeckFactory.CreateDeckByClass(cardClass);
        deck.Clear();
        hand.Clear();

        GameBoard.Instance.GetGraveForClient(clientID.Value).Clear();

        int count = 0;
        foreach (var card in newDeck)
        {
            count++;
            deck.Add(card);
        }
        if (count > 20)

            GameBoard.Instance.SetDeckCountForClient(clientID.Value, count);
    }


    [ServerRpc(RequireOwnership = false)]
    public void BackupDeckServerRpc()
    {
        BackupDeck(); 
    }
    public void BackupDeck()
    {
        deckBackup.Clear();
        GameBoard.Instance.GetGraveForClient(clientID.Value)?.Clear();

        foreach (var card in deck)
        {
            deckBackup.Add(card);
        }
    }


    /// Connections to Server
    [ServerRpc]
    private void SubmitClassServerRpc(CardBase.CardClass chosenClass)
    {
        GameBoard.Instance.SetPlayerClassForClient(clientID.Value, chosenClass);
        playerClass.Value = chosenClass;
    }

    public void resetAfterMatchInternal()
    {
        hand.Clear();
        deck.Clear();

        foreach (var card in deckBackup)
        {
            deck.Add(card);  // Assuming CardData is a struct or deep copy safe
        }

        tempBoardState = null;
        personalSnapshot = null;

        Debug.Log("PlayerState reset after match.");
    }




    private Rect leftPanel = new Rect(10, 10, 300, 400);
    private Rect rightPanel = new Rect(Screen.width - 310, 10, 300, 400);
    private Rect opponentBoardPanel = new Rect(320, 10, 300, 400);

    private Rect yourBoardPanel = new Rect(Screen.width - 620, 10, 300, 400);

    void OnGUI()
    {

        //if (!IsLocalPlayer) return;
        //// Always show opponent info on left
        //GUILayout.BeginArea(leftPanel, GUI.skin.box);
        //DrawOpponentInfo();
        //GUILayout.EndArea();

        //// Show opponent's board ONLY in battle scene, next to opponent info
        //if (SceneManager.GetActiveScene().name == "Battle")
        //{
        //    GUILayout.BeginArea(opponentBoardPanel, GUI.skin.box);
        //    DrawBoard(isOpponent: true);
        //    GUILayout.EndArea();
        //    GUILayout.BeginArea(yourBoardPanel, GUI.skin.box);
        //    DrawBoard(isOpponent: false);
        //    GUILayout.EndArea();
        //}


        //// Always show your info on right
        //GUILayout.BeginArea(rightPanel, GUI.skin.box);
        //DrawPlayerInfo();
        //GUILayout.EndArea();
    }

    void DrawPlayerInfo()
    {
        if (GameBoard.Instance == null) return;

        var localClientId = clientID.Value;
        var isOpponent = false;

        // Grab player data from GameBoard
        int matchScore = GameBoard.Instance.GetMatchScoreForClient(localClientId, isOpponent);
        int seriesScore = GameBoard.Instance.GetSeriesScoreForClient(localClientId, isOpponent);
        int deckCount = GameBoard.Instance.GetDeckCountForClient(localClientId, isOpponent);
        CardBase.CardClass playerClass = GameBoard.Instance.GetPlayerClassForClient(localClientId, isOpponent);
        int cardsDrawnNext = GameBoard.Instance.GetCardsDrawnNextForClient(localClientId, isOpponent);

        GUILayout.Label($"Your Info");
        GUILayout.Label($"Client ID: {clientID.Value}");
        GUILayout.Label($"Match Score: {matchScore}");
        GUILayout.Label($"Series Score: {seriesScore}");
        GUILayout.Label($"Deck Count: {deckCount}");
        GUILayout.Label($"Class: {playerClass}");
        GUILayout.Label($"Cards Drawn Next: {cardsDrawnNext}");
        GUILayout.Label("Deck:");
        if (deck.Count == 0)
        {
            GUILayout.Label("  (empty)");
        }
        else
        {
            int deckIndex = 0;
            foreach (var card in deck)
            {
                string cardStr = card.GetShortFormCardDataString(card);
                GUILayout.Label($"  D{deckIndex++}: {cardStr}");
            }
        }
        var grave = GameBoard.Instance.GetGraveForClient(localClientId, getOpponent: false);
        GUILayout.Label("Graveyard:");
        if (grave.Count == 0)
        {
            GUILayout.Label("  (empty)");
        }
        else
        {
            int graveIndex = 0;
            foreach (var card in grave)
            {
                string cardStr = card.GetShortFormCardDataString(card);
                GUILayout.Label($"  G{graveIndex++}: {cardStr}");
            }
        }

    }

    void DrawOpponentInfo()
    {
        if (GameBoard.Instance == null) return;

        var localClientId = clientID.Value;

        var isOpponent = true;

        // Grab player data from GameBoard
        int matchScore = GameBoard.Instance.GetMatchScoreForClient(localClientId, isOpponent);
        int seriesScore = GameBoard.Instance.GetSeriesScoreForClient(localClientId, isOpponent);
        int deckCount = GameBoard.Instance.GetDeckCountForClient(localClientId, isOpponent);
        CardBase.CardClass playerClass = GameBoard.Instance.GetPlayerClassForClient(localClientId, isOpponent);
        int cardsDrawnNext = GameBoard.Instance.GetCardsDrawnNextForClient(localClientId, isOpponent);

        GUILayout.Label($"Match Score: {matchScore}");
        GUILayout.Label($"Series Score: {seriesScore}");
        GUILayout.Label($"Deck Count: {deckCount}");
        GUILayout.Label($"Class: {playerClass}");
        GUILayout.Label($"Cards Drawn Next: {cardsDrawnNext}");

        var grave = GameBoard.Instance.GetGraveForClient(localClientId, getOpponent: true);
        GUILayout.Label("Graveyard:");
        if (grave.Count == 0)
        {
            GUILayout.Label("  (empty)");
        }
        else
        {
            int graveIndex = 0;
            foreach (var card in grave)
            {
                string cardStr = card.GetShortFormCardDataString(card);
                GUILayout.Label($"  G{graveIndex++}: {cardStr}");
            }
        }

    }

    void DrawBoard(bool isOpponent)
    {
        if (GameBoard.Instance == null) return;

        var localClientId = clientID.Value;

        var board = GameBoard.Instance.GetBoardForClient(localClientId, isOpponent);

        if (isOpponent)
        {
            GUILayout.Label("Opponent Board:");
        }
        else
        {
            GUILayout.Label("Your Board:");
        }


        int zoneIndex = 0;
        foreach (var zone in PlayerBoardState.GetAllZones(board))
        {
            if (zone.hasCard && zone.card != null)
            {
                var c = zone.card;
                string shortCardStr = c.GetShortFormCardDataString(c);
                GUILayout.Label($"Z{zoneIndex++}: {shortCardStr}");
            }
            else
            {
                GUILayout.Label($"Z{zoneIndex++}: Empty");
            }
        }
    }



    ///RPCS

    [ClientRpc]
    public void SendDeckChoiceClientRpc(DeckEffectData[] effectOptions)
    {
        // Client Receives DeckOptions from the server, and sets them locally
        Debug.Log("Received deck effect options via RPC.");

        if (effectOptions == null || effectOptions.Length == 0)
        {
            Debug.LogWarning("No effect options received.");
            return;
        }
        Debug.Log("Received deck effect options via RPC.");

        // Store options in case UI isn't available yet
        pendingEffectOptions = effectOptions;

        Debug.Log($"Received {effectOptions.Length} deck effect options:");
        for (int i = 0; i < effectOptions.Length; i++)
        {
            var effect = effectOptions[i];
            Debug.Log($"Effect #{i + 1}:");
            Debug.Log($"  ID: {effect.EffectID}");
            Debug.Log($"  Label: {effect.Label}");
            Debug.Log($"  Description: {effect.Description}");
        }

    }

    // private void TryApplyDeckEffectUI()
    // {
    //     if (pendingEffectOptions == null) return;

    //     // var ui = UnityEngine.Object.FindFirstObjectByType<DeckEffectSelectionUI>();
    //     if (ui != null)
    //     {
    //         Debug.Log("Applying deck effect UI immediately.");
    //         ui.SetOptions(pendingEffectOptions, this);
    //         pendingEffectOptions = null;
    //     }
    //     else
    //     {
    //         Debug.Log("DeckEffectSelectionUI not found. UI will need to be triggered manually after scene load.");
    //     }
    // }

    public void SubmitDeckModification(string effectID)
    {
        // Overload with no FixedStringListWrapper
        SubmitDeckModification(effectID, new List<string>());
    }

    public void SubmitDeckModification(string effectID, List<string> selectedCardIDsList)
    {
        // Ensure selected cards is initialised
        if (!IsOwner)
        {
            Debug.LogWarning("Attempted to submit deck modification from a non-owner client.");
            return;
        }

        var selectedCardIDsWrapper = new FixedStringListWrapper(selectedCardIDsList);
        SubmitDeckModificationServerRpc(effectID, selectedCardIDsWrapper);
    }

    public void SubmitDeckModification(string effectID, FixedStringListWrapper selectedCardIDs)
    {
        // Ensure selected cards is initialised
        if (!IsOwner)
        {
            Debug.LogWarning("Attempted to submit deck modification from a non-owner client.");
            return;
        }

        SubmitDeckModificationServerRpc(effectID, selectedCardIDs);
    }


    [ServerRpc]
    private void SubmitDeckModificationServerRpc(string effectID, FixedStringListWrapper selectedCardIDs)
    {
        /// Server resolves the selected DeckModification
        Debug.Log($"[Server] Received deck modification: {effectID}");

        DeckEffect effect = DeckEffectManager.Instance.GetEffectByID(effectID);
        if (effect == null)
        {
            Debug.LogWarning($"[Server] Effect ID not found: {effectID}");
            return;
        }
        if (effect.RequiresTargetSelection)
        {
            if (selectedCardIDs.Count != effect.TargetSelectionAmount)
            {
                Debug.LogWarning($"[Server] Invalid number of selected cards for effect {effectID}. Expected: {effect.TargetSelectionAmount}, Received: {selectedCardIDs.Count}");
                return;
            }
        }

        effect.Apply(this,selectedCardIDs);

        Debug.Log("Validating Players DeckModification");
        GameManager.Instance.DeckModificationAppliedHumanValidation(this.clientID.Value);
    }

    public void IncrementMatchPt()
    {
        incrementMatchServerRpc();
    }

    [ServerRpc]
    public void incrementMatchServerRpc()
    {
        Debug.Log("Give Pts called in gameboard");
        GameBoard.Instance.AwardMatchPointToPlayer(clientID.Value);
    }

    public void SubmitSentimentCardModification(FixedString64Bytes cardInstanceID, int sentimentScore, List<(string tagName, float score)> tagScores)
    {
        int index = DeckUtils.FindCardIndexInDeckByInstanceID(deck, cardInstanceID.ToString());
        CardData card = deck[index];

        if (card.cardType == CardBase.CardType.Monster)
        {
            var converted = new List<MonsterTagScore>();
            foreach (var (tagName, score) in tagScores)
            {
                if (Enum.TryParse(tagName, out MonsterCard.Tag tag))
                {
                    converted.Add(new MonsterTagScore { Tag = tag, Score = score });
                }
                else
                {
                    Debug.LogWarning($"Invalid MonsterTag: {tagName}");
                }
            }

            var wrapped = new ListWrapper<MonsterTagScore> { Items = converted };
            SubmitSentimentScoreMonsterCardModificationServerRpc(cardInstanceID, sentimentScore, wrapped);
        }
        else if (card.cardType == CardBase.CardType.Spell)
        {
            var converted = new List<SpellEffectScore>();
            foreach (var (tagName, score) in tagScores)
            {
                if (Enum.TryParse(tagName, out SpellCard.SpellEffect effect))
                {
                    converted.Add(new SpellEffectScore { Effect = effect, Score = score });
                }
                else
                {
                    Debug.LogWarning($"Invalid SpellEffect: {tagName}");
                }
            }

            var wrapped = new ListWrapper<SpellEffectScore> { Items = converted };
            SubmitSentimentScoreSpellCardModificationServerRpc(cardInstanceID, sentimentScore, wrapped);
        }
        else
        {
            Debug.LogError($"Unsupported card type for instanceID {cardInstanceID}");
        }
    }


    [ServerRpc]
    private void SubmitSentimentScoreMonsterCardModificationServerRpc(
    FixedString64Bytes cardInstanceID,
    int sentimentScore,
    ListWrapper<MonsterTagScore> tagScores)
    {
        Debug.Log($"[Server] Sentiment Score Submission received for ClientID: {clientID}, CardID: {cardInstanceID}");

        int index = DeckUtils.FindCardIndexInDeckByInstanceID(deck,cardInstanceID.ToString());
        CardData card = deck[index];

        // First, stat modification
        BuffRange range = BuffRangeHelper.GetMonsterBuffRange(sentimentScore);
        var atkBoost = range.GetRandomBuff();
        var healthBoost = range.GetRandomBuff();

        card.attack = Math.Max(0, card.attack + atkBoost);
        card.health = Math.Max(0, card.health + healthBoost);

        ApplyWeightedMonsterTags(ref card, tagScores);

        deck[index] = card;

    }

    [ServerRpc]
    private void SubmitSentimentScoreSpellCardModificationServerRpc(
    FixedString64Bytes cardInstanceID,
    int sentimentScore,
    ListWrapper<SpellEffectScore> tagScores)
    {
        Debug.Log($"[Server] Sentiment Score Submission received for ClientID: {clientID}, CardID: {cardInstanceID}");

        int index = DeckUtils.FindCardIndexInDeckByInstanceID(deck, cardInstanceID.ToString());
        CardData card = deck[index];

        BuffRange range = BuffRangeHelper.GetSpellBuffRange(sentimentScore);

        for (int i = 0; i < card.spellNumberCount;)
        {
            var spellBoost = range.GetRandomBuff();
            int newValue = Math.Max(0, GetSpellNumber(card, i) + spellBoost);
            SetSpellNumber(ref card, i, newValue);

            if (newValue == 0)
            {
                RemoveSpellNumber(ref card, i);
                // Don't increment i, since we shifted numbers left
            }
            else
            {
                i++; // Only move forward if no removal happened
            }
        }

        int maxToAdd = 2;
        int slotsAvailable = 5 - card.spellEffectCount;
        int toAdd = Math.Min(maxToAdd, slotsAvailable);
        if (toAdd > 0)
        {
            var selectedEffects = new List<SpellCard.SpellEffect>();

            foreach (var item in tagScores.Items)
            {
                if (selectedEffects.Count >= toAdd)
                    break;

                if (item.Score <= 0f)
                    continue;

                float roll = UnityEngine.Random.Range(0f, 1f);
                if (roll <= item.Score)
                    selectedEffects.Add(item.Effect);
            }

            foreach (var effect in selectedEffects)
            {
                int buffValue = Math.Max(0, range.GetRandomBuff());
                if (buffValue == 0)
                    continue;

                int slot = card.spellEffectCount;

                switch (slot)
                {
                    case 0: card.spellEffect0 = effect; card.spellNumber0 = buffValue; break;
                    case 1: card.spellEffect1 = effect; card.spellNumber1 = buffValue; break;
                    case 2: card.spellEffect2 = effect; card.spellNumber2 = buffValue; break;
                    case 3: card.spellEffect3 = effect; card.spellNumber3 = buffValue; break;
                    case 4: card.spellEffect4 = effect; card.spellNumber4 = buffValue; break;
                }

                card.spellEffectCount++;
                card.spellNumberCount++;
            }
        }

        deck[index] = card;
    }


    void ApplyWeightedMonsterTags(ref CardData card, ListWrapper<MonsterTagScore> tagScores, int maxTags = 2)
    {
        var appliedTags = new List<MonsterCard.Tag>();

        foreach (var item in tagScores.Items)
        {
            if (appliedTags.Count >= maxTags)
                break;

            if (item.Score <= 0f)
                continue;

            float roll = UnityEngine.Random.Range(0f, 1f);
            if (roll <= item.Score)
                appliedTags.Add(item.Tag);
        }

        card.monsterTagCount = 0;

        for (int i = 0; i < appliedTags.Count && i < 5; i++)
        {
            switch (i)
            {
                case 0: card.monsterTag0 = appliedTags[i]; break;
                case 1: card.monsterTag1 = appliedTags[i]; break;
                case 2: card.monsterTag2 = appliedTags[i]; break;
                case 3: card.monsterTag3 = appliedTags[i]; break;
                case 4: card.monsterTag4 = appliedTags[i]; break;
            }
        }

        card.monsterTagCount = appliedTags.Count;
    }


    int GetSpellNumber(CardData c, int index) => index switch
    {
        0 => c.spellNumber0,
        1 => c.spellNumber1,
        2 => c.spellNumber2,
        3 => c.spellNumber3,
        4 => c.spellNumber4,
        _ => 0
    };

    void SetSpellNumber(ref CardData c, int index, int value)
    {
        switch (index)
        {
            case 0: c.spellNumber0 = value; break;
            case 1: c.spellNumber1 = value; break;
            case 2: c.spellNumber2 = value; break;
            case 3: c.spellNumber3 = value; break;
            case 4: c.spellNumber4 = value; break;
        }
    }

    void RemoveSpellNumber(ref CardData c, int index)
    {
        // Shift subsequent numbers left
        for (int j = index; j < c.spellNumberCount - 1; j++)
        {
            SetSpellNumber(ref c, j, GetSpellNumber(c, j + 1));
        }
        SetSpellNumber(ref c, c.spellNumberCount - 1, 0);
        c.spellNumberCount--;
    }


}


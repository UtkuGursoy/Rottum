using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;


public class AIPlayerController : PlayerControllerBase
{
    private PlayerState playerState;

    public AIPlayerController(PlayerState state)
    {
        playerState = state;
        
    }

    public override PlayerState PlayerState => playerState;
    public override ulong clientID => playerState.clientID.Value;
    public CardBase.CardClass PlayerClass => playerState.playerClass.Value;

    public override void ChooseClass(CardBase.CardClass chosenClass)
    {
        // AI can directly set class (assuming server authority)
        chosenClass = AutoChooseClass();
        if (playerState.IsServer)
        {
            Debug.Log($"AI Player has chosen the class {chosenClass}");
            playerState.ChooseClass(chosenClass);
            // Debug.Log($"AI Player has chosen the class {chosenClass}");
            // Debug.Log($"Class Before Change {playerState.playerClass.Value}");
            // playerState.playerClass.Value = chosenClass;
            // Debug.Log($"Class After Change {playerState.playerClass.Value}");
            // GameBoard.Instance.SetPlayerClassForClient(clientID,chosenClass);
        }
    }

    // Example AI logic: choose random class (can be called from your game loop)
    private CardBase.CardClass AutoChooseClass()
    {
        var classes = (CardBase.CardClass[])System.Enum.GetValues(typeof(CardBase.CardClass));

        // Filter out Neutral and TestClass
        var validClasses = System.Linq.Enumerable
            .Where(classes, c => c != CardBase.CardClass.Neutral && c != CardBase.CardClass.TestClass)
            .ToArray();

        // Pick a random one
        var randomClass = validClasses[UnityEngine.Random.Range(0, validClasses.Length)];

        return randomClass;
    }


    public void ChooseDeck()
    {
        PlayerState.SetDeckServerRpc(PlayerClass);
    }

    public PlayerBoardState MakeMove()
    {
        var boardState = RandomMove();
        return boardState;
    }

    // public PlayerBoardState MakeRandomMove()
    // {
    //     /// Places cards from hand randomly onto the gameboard
    //     ZoneState[] zones = new ZoneState[6];
    //     System.Random rand = new System.Random();

    //     foreach (var card in playerState.hand)
    //     {
    //         List<int> availableZoneIndices = new List<int>();
    //         for (int i = 0; i < zones.Length; i++)
    //         {
    //             if (!zones[i].hasCard)
    //             {
    //                 availableZoneIndices.Add(i);
    //             }
    //         }

    //         // If all zones are full, stop placing cards
    //         if (availableZoneIndices.Count == 0)
    //             break;

    //         // Pick one of the empty zones at random
    //         int chosenIndex = availableZoneIndices[rand.Next(availableZoneIndices.Count)];

    //         zones[chosenIndex] = new ZoneState
    //         {
    //             card = card,
    //             hasCard = true
    //         };
    //     }

    //     // Group zones into 3 lanes (2 zones each)
    //     PlayerBoardState boardState = new PlayerBoardState
    //     {
    //         lane0 = new LaneState { zone1 = zones[0], zone2 = zones[1] },
    //         lane1 = new LaneState { zone1 = zones[2], zone2 = zones[3] },
    //         lane2 = new LaneState { zone1 = zones[4], zone2 = zones[5] }
    //     };
    //     return boardState;
    // }     
}

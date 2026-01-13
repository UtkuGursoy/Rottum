using UnityEngine;
using System.Collections;
using Unity.Netcode;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using System.Linq;
using Unity.Collections;


public class HumanPlayerController : PlayerControllerBase
{
    private PlayerState playerState;

    public HumanPlayerController(PlayerState state)
    {
        playerState = state;
    }

    public override PlayerState PlayerState => playerState;
    public override ulong clientID => playerState.clientID.Value;
    public CardBase.CardClass PlayerClass => playerState.playerClass.Value;

    private GameSnapshot gameSnapshot;

    public override void ChooseClass(CardBase.CardClass chosenClass)
    {
        playerState.ChooseClass(chosenClass);
    }

    public void MakeRandomMove()
    {
        playerState.tempBoardState = RandomMove();

    }

    public void PlayCard(FixedString64Bytes cardId, int zoneIndex)
    {

        CardData playedCard = default;
        int cardIndexInHand = -1;

        for (int i = 0; i < playerState.hand.Count; i++)
        {

            // Debug.Log("Cards id :" + playerState.hand[i].cardName);

            // Debug.Log("id:" + playerState.hand[i].instanceID + " ==? " + cardId);
            if (playerState.hand[i].instanceID.Equals(cardId))
            {
                playedCard = playerState.hand[i];
                cardIndexInHand = i;
                break;
            }
        }

        Debug.Log("Card Played" + playedCard.cardName);

        if (cardIndexInHand == -1)
        {
            Debug.LogWarning($"HumanPlayerController: Card with ID {cardId} not found in hand. Cannot play.");
            return;
        }

        PlayerBoardState currentBoardState;
        if (playerState.tempBoardState == null)
        {
            currentBoardState = new PlayerBoardState
            {
                lane0 = new LaneState(),
                lane1 = new LaneState(),
                lane2 = new LaneState()
            };
        }
        else
        {
            currentBoardState = playerState.tempBoardState.Value;
        }

        List<ZoneState> zones = PlayerBoardState.GetAllZones(currentBoardState).ToList();

        for (int i = 0; i < zones.Count; i++)
        {
            if (zones[i].hasCard && zones[i].card.instanceID.Equals(cardId) && i != zoneIndex)
            {
                zones[i] = new ZoneState
                {
                    card = new CardData(),
                    hasCard = false
                };
            }
        }

        if (zoneIndex < 0 || zoneIndex >= zones.Count)
        {
            Debug.LogError($"HumanPlayerController: Invalid zone index {zoneIndex}. Aborting card play.");
            return;
        }

        if (zones[zoneIndex].hasCard)
        {
            Debug.LogWarning($"HumanPlayerController: Zone {zoneIndex} is already occupied by {zones[zoneIndex].card.cardName}. Cannot play card here.");
            return;
        }

        zones[zoneIndex] = new ZoneState
        {
            card = playedCard,
            hasCard = true
        };

        playerState.tempBoardState = new PlayerBoardState
        {
            lane0 = new LaneState { zone1 = zones[0], zone2 = zones[1] },
            lane1 = new LaneState { zone1 = zones[2], zone2 = zones[3] },
            lane2 = new LaneState { zone1 = zones[4], zone2 = zones[5] }
        };

        Debug.Log(playerState.tempBoardState);
    }

    public void SubmitLocalMoves(bool recordStats = false)
    {
        if (playerState.tempBoardState == null)
        {
            Debug.Log("Need to set moves locally first!");
            return;
        }
        GameManager.Instance.SubmitPlayerBoardServerRpc(playerState.tempBoardState.Value, playerState.clientID.Value, recordStats);
        playerState.tempBoardState = null;
    }

    public void SubmitToBattleRequest()
    {
        var clientid = playerState.clientID.Value;
        Debug.Log("Submitting Request for Battle Movement");
        GameManager.Instance.ToBattleServerRpc(clientid);
    }

    public void ToDeckSelection()
    {
        var clientid = playerState.clientID.Value;
        Debug.Log("Submitting Request for Deck Selection");
        GameManager.Instance.ToDeckSelectionServerRpc(clientid);
    }
    
}
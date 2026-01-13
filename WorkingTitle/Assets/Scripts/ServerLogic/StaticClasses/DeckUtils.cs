using UnityEngine;
using UnityEditor;
using Unity.Netcode;
using System.IO;
using System.Collections.Generic;
using UnityEngine.XR;
using Unity.VisualScripting;
using System;

public static class DeckUtils
{
    public static void Shuffle(this List<CardData> deck)
    {
        int n = deck.Count;
        for (int i = 0; i < n; i++)
        {
            int r = UnityEngine.Random.Range(i, n);
            (deck[i], deck[r]) = (deck[r], deck[i]);
        }
    }

    public static void DrawCardsInPlace(
        NetworkList<CardData> deck,
        NetworkList<CardData> grave,
        NetworkList<CardData> hand,
        int quantity,
        ulong clientID)
    {
        hand.Clear();

        int drawRemaining = quantity;

        // Draw from the deck
        while (drawRemaining > 0 && deck.Count > 0)
        {
            hand.Add(deck[0]);
            deck.RemoveAt(0);
            drawRemaining--;
        }


        // If needed, shuffle grave into deck and continue drawing
        if (drawRemaining > 0 && grave.Count > 0)
        {
            // Copy grave to a list and shuffle
            List<CardData> shuffledGrave = new List<CardData>();
            foreach (var card in grave)
            {
                shuffledGrave.Add(card);
            }

            grave.Clear();

            /// Set new deck to shuffled Grave
            shuffledGrave.Shuffle();
            foreach (var card in shuffledGrave)
                deck.Add(card);

            // Draw remaining cards
            while (drawRemaining > 0 && deck.Count > 0)
            {
                hand.Add(deck[0]);
                deck.RemoveAt(0);
                drawRemaining--;
            }
        }
        GameBoard.Instance.SetDeckCountForClient(clientID, deck.Count);
        if (drawRemaining > 0)
        {
            /// Then no cards left to draw, empty grave
            Debug.Log("No cards left to draw!");
        }
    }
    public static void ClearHandsToGrave()
    {
        foreach (var player in PlayerManager.Instance.AllPlayers)
        {
            var hand = player.PlayerState.hand;
            var grave = GameBoard.Instance.GetGraveForClient(player.clientID);

            var handCopy = NetworkListToList(hand);

            var board = GameBoard.Instance.GetBoardForClient(player.clientID);
            foreach (var card in handCopy)
            {
                if (PlayerBoardState.IsCardOnBoard(card, board))
                {
                    // Card is on board, remove from hand
                    hand.Remove(card);
                }
                else
                {
                    // Card not on board, remove from hand and add to grave
                    hand.Remove(card);
                    grave.Add(card);
                }
            }

        }
    }
    //Look at both palyers hands
    //If card is on field, remove from hand
    //If card is left in hand, go to grave

    public static List<CardData> NetworkListToList(NetworkList<CardData> networkList)
    {
        var list = new List<CardData>();
        foreach (var card in networkList)
        {
            list.Add(card);
        }
        return list;
    }

    public static int FindCardIndexInDeckByInstanceID(NetworkList<CardData> deck, string id)
    {
        for (int i = 0; i < deck.Count; i++)
        {
            if (deck[i].instanceID.ToString() == id)
            {
                return i;
            }
        }
        Debug.LogError("Card not found in the Deck!");
        throw new Exception($"Card with InstanceID {id} not found in the deck.");
    }


    public static void PrintDeck(NetworkList<CardData> networkDeck)
    {
        var deck = NetworkListToList(networkDeck);

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.AppendLine($"--- Deck contains {deck.Count} cards ---");

        for (int i = 0; i < deck.Count; i++)
        {
            CardData card = deck[i];
            sb.AppendLine($"[{i}] " +
                $"ID: {card.instanceID}, " +
                $"Name: {card.cardName}, " +
                $"Class: {card.cardClass}, " +
                $"Type: {card.cardType}, " +
                $"ImageID: {card.imgID}, " +
                $"Editability: {card.editability}, " +
                $"Category: {card.internalCategory}, " +
                $"ATK: {card.attack} (orig: {card.original_attack}), " +
                $"HP: {card.health} (orig: {card.original_health}), " +
                $"Tags: {GetTagsAsString(card)}, " +
                $"SpellText: {card.spellText}, " +
                $"SpellEffects: {GetSpellEffectsAsString(card)}, " +
                $"SpellNumbers: {GetSpellNumbersAsString(card)}");
        }

        sb.AppendLine("--- End of deck ---");

        Debug.Log(sb.ToString());
    }



    private static string GetTagsAsString(CardData card)
    {
        var tags = new List<string>();
        if (card.monsterTagCount > 0) tags.Add(card.monsterTag0.ToString());
        if (card.monsterTagCount > 1) tags.Add(card.monsterTag1.ToString());
        if (card.monsterTagCount > 2) tags.Add(card.monsterTag2.ToString());
        if (card.monsterTagCount > 3) tags.Add(card.monsterTag3.ToString());
        if (card.monsterTagCount > 4) tags.Add(card.monsterTag4.ToString());
        return string.Join(", ", tags);
    }


    private static string GetSpellEffectsAsString(CardData card)
    {
        var effects = new List<string>();
        if (card.spellEffectCount > 0) effects.Add(card.spellEffect0.ToString());
        if (card.spellEffectCount > 1) effects.Add(card.spellEffect1.ToString());
        if (card.spellEffectCount > 2) effects.Add(card.spellEffect2.ToString());
        if (card.spellEffectCount > 3) effects.Add(card.spellEffect3.ToString());
        if (card.spellEffectCount > 4) effects.Add(card.spellEffect4.ToString());
        return string.Join(", ", effects);
    }


    private static string GetSpellNumbersAsString(CardData card)
    {
        var numbers = new List<int>();
        if (card.spellNumberCount > 0) numbers.Add(card.spellNumber0);
        if (card.spellNumberCount > 1) numbers.Add(card.spellNumber1);
        if (card.spellNumberCount > 2) numbers.Add(card.spellNumber2);
        if (card.spellNumberCount > 3) numbers.Add(card.spellNumber3);
        if (card.spellNumberCount > 4) numbers.Add(card.spellNumber4);
        return string.Join(", ", numbers);
    }

}


    
    



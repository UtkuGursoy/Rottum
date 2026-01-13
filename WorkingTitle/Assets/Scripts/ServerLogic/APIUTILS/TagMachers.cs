using System;
using UnityEngine;

// ─── Request DTO ──────────────────────────────────────────────────────────────
[Serializable]
public class TagMatchRequestDTO : BehaviourDTO
{
    public CardDTO[] cards;

    public TagMatchRequestDTO(CardDTO[] cards)
    {
        this.cards = cards;
    }
}

// ─── Card payload DTO ─────────────────────────────────────────────────────────
[Serializable]
public class CardDTO : BehaviourDTO
{
    public string prompt;
    public string name;
    public string card_id;
    public string class_name;
    public string type;

    public CardDTO(string prompt, string name, string card_id, string class_name, string type)
    {
        this.prompt     = prompt;
        this.name       = name;
        this.card_id    = card_id;
        this.class_name = class_name;
        this.type       = type;
    }
}

// ─── Poll‐status / response DTO ────────────────────────────────────────────────
[Serializable]
public class TagStatusResponseDTO : BehaviourDTO
{
    public string status;                // "running" | "done" | "error"
    public TagMatchResultDTO[] result;   // present when status == "done"
    public string message;               // present when status == "error"
}

// ─── One card’s matching result ───────────────────────────────────────────────
[Serializable]
public class TagMatchResultDTO : BehaviourDTO
{
    public string cardId;
    public string cardType;
    public TagDTO[] tags;
}

// ─── One tag + score ──────────────────────────────────────────────────────────
[Serializable]
public class TagDTO : BehaviourDTO
{
    public string tag;
    public float score;
}

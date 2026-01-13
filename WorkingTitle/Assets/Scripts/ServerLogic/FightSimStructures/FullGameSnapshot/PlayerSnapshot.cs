using System.Collections.Generic;
using Unity.Collections;
using System;

[System.Serializable]
public class PlayerSnapshot
{
    public List<BattleCardInstance> hand;
    public List<BattleCardInstance> grave;
    public List<BattleCardInstance> deck; // optional, if needed for effects like "draw"
    public PlayerBoardBattleState board;
    public int matchScore;

    public int cardsDrawnNext = 3;

    public int damageTaken;
}
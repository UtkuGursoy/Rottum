using System.Collections.Generic;


public class OpponentSnapshot
{
    public PlayerBoardBattleState board;
    public int matchScore;
    public int cardsDrawnNext;
    public int damageTaken;
    public List<BattleCardInstance> grave; 
}
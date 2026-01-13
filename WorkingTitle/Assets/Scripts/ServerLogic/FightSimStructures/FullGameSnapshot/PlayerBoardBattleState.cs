using System.Collections.Generic;
using Unity.Collections;
using System;

[System.Serializable]
public class PlayerBoardBattleState
{
    public LaneBattleState lane0 = new LaneBattleState();
    public LaneBattleState lane1 = new LaneBattleState();
    public LaneBattleState lane2 = new LaneBattleState();
}


public static class PlayerBoardBattleStateExtensions
{
    // Return lane by index: 0,1,2
    public static LaneBattleState GetLane(this PlayerBoardBattleState board, int laneIndex)
    {
        return laneIndex switch
        {
            0 => board.lane0,
            1 => board.lane1,
            2 => board.lane2,
            _ => null
        };
    }

    // Number of lanes on the board
    public static int LaneCount(this PlayerBoardBattleState board)
    {
        return 3;
    }

}
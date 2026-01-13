using System;

[System.Serializable]
public class LaneBattleState
{
    public BattleCardInstance zone1;
    public BattleCardInstance zone2;

}


public static class LaneBattleStateExtensions
{
    // Return zone card by index: 0 or 1 (mapping to zone1 and zone2)
    public static BattleCardInstance GetZone(this LaneBattleState lane, int zoneIndex)
    {
        return zoneIndex switch
        {
            0 => lane.zone1,
            1 => lane.zone2,
            _ => null
        };
    }

    public static void SetZone(this LaneBattleState lane, int zoneIndex, BattleCardInstance card)
    {
        switch (zoneIndex)
        {
            case 0:
                lane.zone1 = card;
                break;
            case 1:
                lane.zone2 = card;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(zoneIndex), "Zone index must be 0 or 1");
        }
    }

    // Number of zones in lane
    public static int ZoneCount(this LaneBattleState lane)
    {
        return 2;
    }
    
}
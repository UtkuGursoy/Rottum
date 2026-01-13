using System.Collections.Generic;


public class ClientGameSnapshot
{
    public PlayerSnapshot localPlayerSnapshot;     // full info for self
    public OpponentSnapshot opponentSnapshot;      // limited info for opponent
    // Add other public game-wide info as needed
}
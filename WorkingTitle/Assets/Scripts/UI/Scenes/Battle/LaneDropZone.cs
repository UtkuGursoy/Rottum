// LaneDropZone.cs
using UnityEngine;

public class LaneDropZone : MonoBehaviour
{
    [Tooltip("The index of the game zone this drop point corresponds to (0-5).")]
    public int zoneIndex;

    [Tooltip("The index of the player (0: you, 1: opponent).")]
    public int playerIndex;
}
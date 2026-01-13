using UnityEngine;

public class RandomMoveButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnRandomMoveButtonPressed()
    {
        PlayerManager.Instance.LocalHumanPlayer.MakeRandomMove();

    }
}

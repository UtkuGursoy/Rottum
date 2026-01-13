using UnityEngine;

public class GivePtButton : MonoBehaviour
{

    public void giveMatchPt()
    {
        Debug.Log("In the point button");
        PlayerManager.Instance.LocalHumanPlayer.PlayerState.IncrementMatchPt();

    }


}

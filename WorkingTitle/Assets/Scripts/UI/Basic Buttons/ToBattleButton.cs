using UnityEngine;

public class ToBattleButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnToBattleButtonPressed()
    {
        PlayerManager.Instance.LocalHumanPlayer.SubmitToBattleRequest();
        AudioManager.Instance.PlayClickSound();

    }
}

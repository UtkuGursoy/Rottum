using UnityEngine;
using System;
using UnityEngine.UI;

public class MovesSubmittedButton : MonoBehaviour
{
    public static event Action OnMovesSubmitted;
    
    //private void Awake()
    //{
    //    // start visible
    //    gameObject.SetActive(true);
    //    SeeResultButton.OnSeeResults     += HandleSeeResults;
    //    NextRoundButton.OnNextRound      += HandleNextRound;
    //}

    //private void HandleSeeResults()    => gameObject.SetActive(false);
    //private void HandleNextRound()     => gameObject.SetActive(true);

    //private void OnDestroy()
    //{
    //    SeeResultButton.OnSeeResults -= HandleSeeResults;
    //    NextRoundButton.OnNextRound  -= HandleNextRound;
    //}

    public void SubmitMovesButtonPressed()
    {
        if (PlayerManager.Instance.LocalHumanPlayer.PlayerState.tempBoardState == null)
        {
            Debug.Log("Submit button pressed, but no moves available to submit.");
            return;
        }

        PlayerManager.Instance.LocalHumanPlayer.SubmitLocalMoves();
        GameManager.Instance.clientReadyToSeeResult();
        ActionLogEntry.DumpActionLog();
        ActionReplayManager.Instance.SetIntractable();
        OnMovesSubmitted?.Invoke();
    }
}

using UnityEngine;
using System;

public class SeeResultButton : MonoBehaviour
{
    public static event Action OnSeeResults;

    // SeeResultButton.cs
    //private void Awake()
    //{
    //    // start hidden
    //    gameObject.SetActive(false);
    //    MovesSubmittedButton.OnMovesSubmitted += HandleMovesSubmitted;
    //    NextRoundButton.OnNextRound          += HandleNextRound;
    //}

    //private void HandleMovesSubmitted() => gameObject.SetActive(true);
    //private void HandleNextRound()      => gameObject.SetActive(false);


    //private void OnDestroy()
    //{
    //    MovesSubmittedButton.OnMovesSubmitted -= HandleMovesSubmitted;
    //    NextRoundButton.OnNextRound     -= HandleNextRound;
    //}

    public void OnSeeResultButtonPressed()
    {
        GameManager.Instance.clientReadyToSeeResult();
        ActionLogEntry.DumpActionLog();
        //gameObject.SetActive(false);
        OnSeeResults?.Invoke();
    }
}

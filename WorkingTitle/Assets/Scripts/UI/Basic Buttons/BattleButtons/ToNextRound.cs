using UnityEngine;
using System;
using UnityEngine.UI;

public class NextRoundButton : MonoBehaviour
{
    public static event Action OnNextRound;
    
    // NextRoundButton.cs
    //private void Awake()
    //{
    //    // start hidden
    //    gameObject.SetActive(false);
    //    SeeResultButton.OnSeeResults       += HandleSeeResults;
    //    MovesSubmittedButton.OnMovesSubmitted += HandleMovesSubmitted;
    //}

    //private void HandleSeeResults()      => gameObject.SetActive(true);
    //private void HandleMovesSubmitted()  => gameObject.SetActive(false);


    //private void OnDestroy()
    //{
    //    SeeResultButton.OnSeeResults      -= HandleSeeResults;
    //    MovesSubmittedButton.OnMovesSubmitted -= HandleMovesSubmitted;
    //}

    public void toNextRound()
    {
        GameManager.Instance.nextRoundRequest();
        BalleUIObject.Instance.DamageBar.ResetBar();
        BalleUIObject.Instance.SetGivenDamage();
        OnNextRound?.Invoke();
    }
}

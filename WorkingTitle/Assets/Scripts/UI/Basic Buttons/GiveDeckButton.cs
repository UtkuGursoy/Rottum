using UnityEngine;

public class GiveDeckButton : MonoBehaviour
{
    public void OnGiveDeckButtonPressed()
    {
        GameManager.Instance.DefaultDeck();

    }
}

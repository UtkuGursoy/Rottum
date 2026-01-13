using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayVsHumanButton : MonoBehaviour
{
    public void OnPlayVsHumanButtonPressed()
    {
        GameManager.Instance.PlayVsHumanHost();
    }

    public void OnPlayVsHumanButtonGuestPressed()
    {
        GameManager.Instance.PlayVsHumanGuest();
        

    }
}

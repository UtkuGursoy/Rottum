using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class PlayVsAIButton : MonoBehaviour
{
    public void OnPlayVsAIButtonPressed()
    {
        GameManager.Instance.PlayVsAI();

    }
}

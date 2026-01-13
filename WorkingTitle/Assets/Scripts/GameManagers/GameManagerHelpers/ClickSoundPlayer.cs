using UnityEngine;

public class ClickSoundPlayer : MonoBehaviour
{
    public void PlayClickSound()
    {
        AudioManager.Instance.PlayClickSound();
    }
}
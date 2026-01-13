using UnityEngine;

public class AudioListenerManager : MonoBehaviour
{
    private static bool audioListenerExists = false;

    void Awake()
    {
        AudioListener listener = GetComponent<AudioListener>();

        if (listener != null)
        {
            if (!audioListenerExists)
            {
                audioListenerExists = true;
                DontDestroyOnLoad(gameObject);
                listener.enabled = true;
            }
            else
            {
                listener.enabled = false;
            }
        }
    }
}

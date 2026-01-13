using UnityEngine;

public class DontDestroyNetworkPlayer : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
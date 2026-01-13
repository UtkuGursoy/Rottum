using Unity.Netcode;
using UnityEngine;

public class NetworkStarter : MonoBehaviour
{
    public static NetworkStarter Instance { get; private set; }

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Ensure only one instance exists
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Persist across scene loads if needed
    }

    public void StartServer()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("No NetworkManager found in the scene!");
            return;
        }

        if (!NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.StartServer();
            Debug.Log("Server started.");
        }
        else
        {
            Debug.Log("Server already running.");
        }
    }

    public void StartHost()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("No NetworkManager found in the scene!");
            return;
        }

        if (!NetworkManager.Singleton.IsHost)
        {
            NetworkManager.Singleton.StartHost();
            Debug.Log("Host started.");
        }
        else
        {
            Debug.Log("Host already running.");
        }
    }

    public void StartClient()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("No NetworkManager found in the scene!");
            return;
        }

        if (!NetworkManager.Singleton.IsClient)
        {
            NetworkManager.Singleton.StartClient();
            Debug.Log("Client started.");
        }
        else
        {
            Debug.Log("Client already running.");
        }
    }
}

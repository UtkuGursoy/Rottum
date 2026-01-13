using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class NetworkObjectLogger : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneUnloaded(Scene scene)
    {
        Debug.Log($"Scene {scene.name} has been unloaded. Active NetworkObjects:");

        if (NetworkManager.Singleton == null)
        {
            Debug.Log("NetworkManager.Singleton is null");
            return;
        }

        var spawnedObjects = NetworkManager.Singleton.SpawnManager.SpawnedObjectsList;

        if (spawnedObjects == null || spawnedObjects.Count == 0)
        {
            Debug.Log("No active NetworkObjects found.");
            return;
        }

        foreach (var netObj in spawnedObjects)
        {
            Debug.Log($" - {netObj.gameObject.name} (NetworkObjectId: {netObj.NetworkObjectId})");
        }
    }
}

#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Unity.Netcode;
using System.Reflection;

public class FindNetworkPrefabHashReflection : EditorWindow
{
    [MenuItem("Tools/Find NetworkPrefab by Hash (Reflection)")]
    static void FindHash()
    {
        uint targetHash = 3340566510u;
        string[] guids = AssetDatabase.FindAssets("t:GameObject");
        bool found = false;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var networkObject = prefab.GetComponent<NetworkObject>();
            if (networkObject != null)
            {
                // Use reflection to get the private field _globalObjectIdHash
                var field = typeof(NetworkObject).GetField("_globalObjectIdHash", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    uint hash = (uint)field.GetValue(networkObject);
                    if (hash == targetHash)
                    {
                        Debug.Log($"FOUND prefab: {prefab.name} at {path}");
                        found = true;
                        break;
                    }
                }
                else
                {
                    Debug.LogError("Could not find field '_globalObjectIdHash' in NetworkObject.");
                    break;
                }
            }
        }
        if (!found)
        {
            Debug.LogError($"Prefab with hash {targetHash} not found in project.");
        }
    }
}
#endif

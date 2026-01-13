using System;
using System.Collections;
using UnityEngine;

public class ImageDownloadService : MonoBehaviour
{
    public static ImageDownloadService Instance { get; private set; }

    void Awake()
    {
        if (Instance==null) { Instance=this; DontDestroyOnLoad(this); }
        else Destroy(this);
    }

    // download a single image
    public void Download(string newId, string url, Action<string, Texture2D> onDone)
    {
        StartCoroutine( DownloadCoroutine(newId, url, onDone) );
    }

    private IEnumerator DownloadCoroutine(string newId, string url, Action<string, Texture2D> onDone)
    {
        using var uwr = UnityEngine.Networking.UnityWebRequestTexture.GetTexture(url);
        yield return uwr.SendWebRequest();

        if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            var tex = UnityEngine.Networking.DownloadHandlerTexture.GetContent(uwr);
            onDone?.Invoke(newId, tex);
        }
        else
        {
            Debug.LogError($"Failed to download {url}: {uwr.error}");
            onDone?.Invoke(newId, null);
        }
    }
}

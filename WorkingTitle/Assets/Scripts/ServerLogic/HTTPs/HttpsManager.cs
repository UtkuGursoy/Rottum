using System;
using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class HttpManager : MonoBehaviour
{
    public static HttpManager Instance { get; private set; }

    [Header("API Settings")]
    [SerializeField, Tooltip("Base URL for your backend (e.g. http://localhost:5000)")]
    private string baseUrl = "http://localhost:5000";

    public string BaseUrl => baseUrl;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // ─── kick off a new image‐generation job ────────────────────────────────────────
    public void StartFetchImage(
        FetchImageRequestDTO dto,
        Action<string> onJobCreated,
        Action<string> onError
    )
    {
        StartCoroutine(PostJson(
            $"{baseUrl}/start_fetch",
            dto.ToJson(),
            body =>
            {
                try
                {
                    // expected { "job_id": "abcd1234" }
                    var wrapper = JsonUtility.FromJson<JobIdWrapper>(body);
                    onJobCreated?.Invoke(wrapper.job_id);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"StartFetch parse error: {e.Message}\n{body}");
                }
            },
            onError
        ));
    }

        // ─── kick off a new tag‐match job ────────────────────────────────────────────
    public void StartTagMatch(
        TagMatchRequestDTO dto,
        Action<string> onJobCreated,
        Action<string> onError
    )
    {
        StartCoroutine(PostJson(
            $"{baseUrl}/start_tag_match",
            dto.ToJson(),
            body =>
            {
                try
                {
                    var wrapper = JsonUtility.FromJson<JobIdWrapper>(body);
                    onJobCreated?.Invoke(wrapper.job_id);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"StartTagMatch parse error: {e.Message}\n{body}");
                }
            },
            onError
        ));
    }

    public void StartScorePrompt(
        ScoreRequestDTO dto,
        Action<string> onJobCreated,
        Action<string> onError
    )
    {
        StartCoroutine(PostJson(
            $"{baseUrl}/start_score",
            dto.ToJson(),
            body =>
            {
                try
                {
                    var wrapper = JsonUtility.FromJson<JobIdWrapper>(body);
                    onJobCreated?.Invoke(wrapper.job_id);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"StartScore parse error: {e.Message}\n{body}");
                }
            },
            onError
        ));
    }

    // ─── poll for that tag‐match job’s status ────────────────────────────────────
    public void PollTagStatus(
        string jobId,
        Action<TagStatusResponseDTO> onStatus,
        Action<string> onError
    )
    {
        string url = $"{baseUrl}/tag_status/{jobId}";
        StartCoroutine(GetStatusCoroutine<TagStatusResponseDTO>(url, onStatus, onError));
    }


    // ─── poll for that job’s status ────────────────────────────────────────────────
    public void PollFetchStatus(
        string jobId,
        Action<FetchStatusResponseDTO> onStatus,
        Action<string> onError
    )
    {
        string url = $"{baseUrl}/status/{jobId}";
        StartCoroutine(GetStatusCoroutine<FetchStatusResponseDTO>(url, onStatus, onError));
    }

    // ─── poll for that scoring job’s status ───────────────────────────────────────
    public void PollScoreStatus(
        string jobId,
        Action<ScoreStatusResponseDTO> onStatus,
        Action<string> onError
    )
    {
        string url = $"{baseUrl}/score_status/{jobId}";
        StartCoroutine(GetStatusCoroutine<ScoreStatusResponseDTO>(url, onStatus, onError));
    }


    // ─── poll‐until‐done helper ────────────────────────────────────────────────
    public void PollJobUntilDone<T>(
        string jobEndpoint,               // e.g. "status" or "score_status"
        string jobId,
        Action<T> onDone,
        Action<string> onError,
        float pollInterval = 2.0f         // seconds between polls ------------------------------------------------------------- Wichtig
    ) where T : class, new()
    {
        string url = $"{baseUrl}/{jobEndpoint}/{jobId}";
        StartCoroutine(PollJobCoroutine(url, onDone, onError, pollInterval));
    }

    private IEnumerator PollJobCoroutine<T>(
        string url,
        Action<T> onDone,
        Action<string> onError,
        float interval
    ) where T : class, new()
    {
        while (true)
        {
            using var www = UnityWebRequest.Get(url);
            www.timeout = 5;
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                T resp;
                try
                {
                    resp = JsonUtility.FromJson<T>(www.downloadHandler.text);
                }
                catch (Exception e)
                {
                    onError?.Invoke($"JSON parse error: {e.Message}\n{www.downloadHandler.text}");
                    yield break;
                }

                // assume T has a 'status' field we can inspect…
                var statusField = typeof(T).GetField("status");
                if (statusField != null &&
                    statusField.GetValue(resp)?.ToString() == "running")
                {
                    // still running, try again
                }
                else
                {
                    // either done or error
                    onDone?.Invoke(resp);
                    yield break;
                }
            }
            else
            {
                if (www.responseCode == 404)
                {
                    // the server already consumed it ⇒ treat as “done”  
                    // we don’t have a body, but the job must have succeeded  
                    onDone?.Invoke(new T());
                    yield break;
                }
                onError?.Invoke($"HTTP {www.responseCode} on GET {url}: {www.error}");
                yield break;
            }

            yield return new WaitForSeconds(interval);
        }
    }

    // ─── shared GET‐status coroutine ────────────────────────────────────────────────
    private IEnumerator GetStatusCoroutine<T>(
        string url,
        Action<T> onStatus,
        Action<string> onError
    ) where T : class, new()
    {
        using var www = UnityWebRequest.Get(url);
        www.timeout = 10;
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            try
            {
                var resp = JsonUtility.FromJson<T>(www.downloadHandler.text);
                onStatus?.Invoke(resp);
            }
            catch (Exception e)
            {
                onError?.Invoke($"Status parse error: {e.Message}\n{www.downloadHandler.text}");
            }
        }
        else
        {
            onError?.Invoke($"HTTP {www.responseCode} on GET {url}: {www.error}");
        }
    }


    // ─── your legacy /score & /batch_images endpoints ─────────────────────────────
    public void PostScorePrompt(
        ScoreRequestDTO dto,
        Action<string> onSuccess,
        Action<string> onError
    ) => StartCoroutine(PostJson(
        $"{baseUrl}/score", dto.ToJson(), onSuccess, onError
    ));

    public void PostBatchFetchImages(
        BatchFetchImageRequestDTO dto,
        Action<BatchFetchImageResponseDTO> onSuccess,
        Action<string> onError
    ) => StartCoroutine(PostDto<BatchFetchImageRequestDTO, BatchFetchImageResponseDTO>(
        $"{baseUrl}/batch_images", dto, onSuccess, onError
    ));

    // ─── low‐level POST helper for raw JSON bodies ────────────────────────────────
    private IEnumerator PostJson(
        string url,
        string json,
        Action<string> onSuccess,
        Action<string> onError
    )
    {
        using var www = new UnityWebRequest(url, "POST")
        {
            uploadHandler   = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
            downloadHandler = new DownloadHandlerBuffer(),
            timeout         = 120
        };
        www.SetRequestHeader("Content-Type", "application/json");
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
            onSuccess?.Invoke(www.downloadHandler.text);
        else
            onError?.Invoke($"HTTP {www.responseCode}: {www.error}\n{www.downloadHandler.text}");
    }

    // ─── low‐level POST helper for strong‐typed DTOs ──────────────────────────────
    private IEnumerator PostDto<TReq,TResp>(
        string url,
        TReq dto,
        Action<TResp> onSuccess,
        Action<string> onError
    ) where TReq : BehaviourDTO where TResp : class, new()
    {
        string json = dto.ToJson();
        using var www = new UnityWebRequest(url, "POST")
        {
            uploadHandler   = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)),
            downloadHandler = new DownloadHandlerBuffer(),
            timeout         = 129
        };
        www.SetRequestHeader("Content-Type", "application/json");
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            try
            {
                var resp = JsonUtility.FromJson<TResp>(www.downloadHandler.text);
                onSuccess?.Invoke(resp);
            }
            catch (Exception e)
            {
                onError?.Invoke($"JSON parse error: {e.Message}\n{www.downloadHandler.text}");
            }
        }
        else
        {
            onError?.Invoke($"HTTP {www.responseCode}: {www.error}\n{www.downloadHandler.text}");
        }
    }

    // ─── small wrapper just to pull `job_id` out of the JSON ─────────────────────
    [Serializable]
    private class JobIdWrapper
    {
        public string job_id;
    }
}

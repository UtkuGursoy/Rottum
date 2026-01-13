using System;
using System.Collections.Generic;

[Serializable]
public class ImageFetchResult : BehaviourDTO
{
    public string old_id;
    public string new_id;
    public string url;
}

[Serializable]
public class BatchFetchImageResponseDTO :BehaviourDTO
{
    public List<ImageFetchResult> results;
    public int time_ms;
}
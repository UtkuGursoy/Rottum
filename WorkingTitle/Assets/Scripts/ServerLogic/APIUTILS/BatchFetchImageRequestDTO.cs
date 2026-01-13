using System;
using System.Collections.Generic;

[Serializable]
public class BatchFetchImageRequestDTO : BehaviourDTO
{
    public List<int> image_ids;
    public string prompt;

    public BatchFetchImageRequestDTO(List<int> ids, string prompt)
    {
        this.image_ids = ids;
        this.prompt     = prompt;
    }
}
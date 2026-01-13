using System;

[Serializable]
public class FetchImageRequestDTO : BehaviourDTO
{
    public int image_id;
    public string prompt;

    public FetchImageRequestDTO(int id, string prompt)
    {
        this.image_id = id;
        this.prompt   = prompt;
    }
}
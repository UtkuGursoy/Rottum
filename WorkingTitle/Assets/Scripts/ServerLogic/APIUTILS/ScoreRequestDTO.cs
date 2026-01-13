using System;

[Serializable]
public class ScoreRequestDTO : BehaviourDTO
{
    public string user_prompt;
    public string theme;

    public ScoreRequestDTO(string prompt, string theme = null)
    {
        this.user_prompt = prompt;
        this.theme = theme;
    }
}

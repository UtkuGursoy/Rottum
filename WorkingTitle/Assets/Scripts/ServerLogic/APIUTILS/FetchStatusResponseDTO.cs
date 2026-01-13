using System;

[Serializable]
public class FetchStatusResponseDTO : BehaviourDTO
{
    public string status;    // "running" | "done" | "error"
    public string old_id;   
    public string new_id;   
    public string url;      
    public int time_ms;     
    public string message; 
    public string traceback;
}

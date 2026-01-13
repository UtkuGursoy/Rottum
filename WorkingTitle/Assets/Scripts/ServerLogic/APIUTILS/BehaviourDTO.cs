using System;
using UnityEngine;

[Serializable]
public abstract class BehaviourDTO
{
    public string ToJson()
    {
        return JsonUtility.ToJson(this);
    }
}

using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Vector3EventChannelSO", menuName = "Events/Vector3EventChannelSO")]
public class Vector3EventChannelSO : ScriptableObject
{
    public UnityAction<Vector3> OnEventRaised;

    public void RaiseEvent(Vector3 value)
    {
        if (OnEventRaised != null)
        {
            OnEventRaised.Invoke(value);
        }
        else
        {
            Debug.LogWarning($"[Event Channel] {name}' raised, but no subscribers are listening");
        }
    }
}

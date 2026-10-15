using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GameObjectEventChannel", menuName = "Events/GameObject Event Channel")]
public class GameObjectEventChannelSO : ScriptableObject
{
    public UnityAction<GameObject> OnEventRaised;

    public void RaiseEvent(GameObject value)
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
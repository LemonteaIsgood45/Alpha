using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "GameObjectVector3EventChannelSO", menuName = "Events/GameObjectVector3EventChannelSO")]
public class GameObjectVector3EventChannelSO : ScriptableObject
{
    public UnityAction<Vector3, GameObject> OnEventRaised;

    public void RaiseEvent(Vector3 vector3, GameObject gameObject)
    {
        if (OnEventRaised != null)
        {
            OnEventRaised.Invoke(vector3, gameObject);
        }
        else
        {
            Debug.LogWarning($"[Event Channel] {name}' raised, but no subscribers are listening");
        }
    }
}

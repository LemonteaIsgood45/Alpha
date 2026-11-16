using UnityEngine;

public class HandGestureWeapon : MonoBehaviour
{
    [SerializeField] private BoolEventChannelSO _activeEventChannel;

    private void Update()
    {
        if (GameManager.instance.isHandGestureMode)
        {
            var g = GestureReceiver.Instance;
            if (g.Shooting)
            {
                _activeEventChannel.RaiseEvent(true);
            } 
            else
            {
                _activeEventChannel.RaiseEvent(false);
            }
        }
    }
}

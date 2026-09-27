using UnityEngine;

public class AimWeapon : MonoBehaviour, IWeapon
{
    [SerializeField] private BoolEventChannelSO _boolEventChannel;

    private void OnEnable()
    {
        _boolEventChannel.OnEventRaised += OnActive;
    }

    private void OnDisable()
    {
        _boolEventChannel.OnEventRaised -= OnActive;
    }

    private void Active()
    {
        Debug.Log($"This {name} weapon is activated");
    }

    private void DeActive()
    {
        Debug.Log($"This {name} weapon is deactivated");
    }

    public void OnActive(bool value)
    {
        if (value)
        {
            Active();
        }
        else
        {
            DeActive();
        }
    }
}

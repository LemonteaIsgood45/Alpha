using UnityEngine;
using UnityEngine.UI;

public class HandGestureToggle : MonoBehaviour
{
    [SerializeField] private Toggle myToggle;
    [SerializeField] private GestureProcessLauncher _launcher;
    [SerializeField] private GestureWaitingScreen _waitingScreen;

    private void OnEnable()
    {
        myToggle.onValueChanged.AddListener(OnToggleChanged);
        _waitingScreen.OnFailed.AddListener(OnStartFailed);
    }

    private void OnDisable()
    {
        myToggle.onValueChanged.RemoveListener(OnToggleChanged);
        _waitingScreen.OnFailed.RemoveListener(OnStartFailed);
    }

    private void OnToggleChanged(bool isOn)
    {
        GameManager.instance.isHandGestureMode = isOn;
        _launcher.SetEnabled(isOn);

        if (isOn) _waitingScreen.Begin();
        else _waitingScreen.Cancel();
    }

    private void OnStartFailed()
    {
        GameManager.instance.isHandGestureMode = false;
        myToggle.SetIsOnWithoutNotify(false);
    }

    public void SetToggleState(bool state, bool triggerEvent = true)
    {
        if (triggerEvent)
        {
            myToggle.isOn = state;
        }
        else
        {
            myToggle.SetIsOnWithoutNotify(state);
        }
    }

    public void TurnOff(bool triggerEvent = true)
    {
        SetToggleState(false, triggerEvent);
    }
}
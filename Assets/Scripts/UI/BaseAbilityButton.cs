using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BaseAbilityButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("BoolEventChannel")]
    [SerializeField] private BoolEventChannelSO _boolEventChannel;

    public bool IsInstant;
    
    private bool _clicked = false;

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        //hovershit
    }

    private void OnEnable()
    {
        _boolEventChannel.OnEventRaised += OnActive;
    }

    private void OnDisable()
    {
        _boolEventChannel.OnEventRaised -= OnActive;
    }

    private void OnActive(bool value)
    {
        _clicked = value;
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        _clicked = !_clicked;

        if (_boolEventChannel != null)
        {
            if (IsInstant)
            {
                if (_clicked)
                {
                    _boolEventChannel.RaiseEvent(true);
                }
                _clicked = false;
            }
            else
            {
                _boolEventChannel.RaiseEvent(_clicked);
            }
        }
        else
        {
            Debug.Log($"No event channel in this! {name}");
        }
    }
}

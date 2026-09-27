using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BaseAbilityButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("BoolEventChannel")]
    [SerializeField] private BoolEventChannelSO boolEventChannel;

    public bool IsInstant;
    
    private bool _clicked = false;

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        //hovershit
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        _clicked = !_clicked;

        if (boolEventChannel != null)
        {
            if (IsInstant)
            {
                if (_clicked)
                {
                    boolEventChannel.RaiseEvent(true);
                }
                _clicked = false;
            }
            else
            {
                boolEventChannel.RaiseEvent(_clicked);
            }
        }
        else
        {
            Debug.Log($"No event channel in this! {name}");
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

public class SettingButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [SerializeField] private VoidEventChannelSO _onPressed;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_onPressed != null)
        {
            _onPressed.RaiseEvent();
        }
    }

    // Hovering stuff
    public void OnPointerEnter(PointerEventData eventData)
    {

    }
}

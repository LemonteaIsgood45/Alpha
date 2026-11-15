using UnityEngine;
using UnityEngine.EventSystems;

public class QuitButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        OnQuit();
    }

    // Hovering stuffs
    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    private void OnQuit()
    {
        Application.Quit();
    }
}

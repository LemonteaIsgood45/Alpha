using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuButton : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        ToMainMenu();
    }

    private void ToMainMenu()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}

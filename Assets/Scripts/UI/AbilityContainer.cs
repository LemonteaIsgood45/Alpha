using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AbilityContainer : MonoBehaviour
{
    [SerializeField] private List<Button> _buttons;

    private void Awake()
    {
        foreach (var button in _buttons)
        {
            Instantiate(button, transform);
        }
    }
}

using System;
using UnityEngine;

public class MenuNavBar : MonoBehaviour
{
    [SerializeField] private MenuElement[] menuElements;
    
    public static MenuNavBar Instance { get; private set; }
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ToggleListeners( true );
    }

    public void ToggleListeners( bool toggle )
    {
        foreach( MenuElement element in menuElements )
        {
            element.MenuButton.onClick.SetListener( () => OnMenuElementClicked( element ), toggle );
        }
    }

    private void OnMenuElementClicked( MenuElement element )
    {
        BasicScreenController.ShowScreenOfType( element.screenType );
    }
}

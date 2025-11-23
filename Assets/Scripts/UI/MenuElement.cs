using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuElement : MonoBehaviour
{
    [ SerializeField ] private Button menuButton;
    [ SerializeField ] private Image menuImage;
    [ SerializeField ] private TMP_Text menuText;
    [SerializeField] private Color selectedTextColor;
    [ SerializeField ] private Color selectedImageColor;
    [SerializeField] private Color unselectedTextColor;
    [ SerializeField ] private Color unselectedImageColor;
    
    public EScreenType screenType;

    private void Start()
    {
        ToggleListeners( true );
    }

    private void OnDestroy()
    {
        ToggleListeners( false );
    }
    
    private void ToggleListeners(bool toggle)
    {
        BasicScreenController.onScreenChangedEvent.SetListener( OnScreenChanged, toggle );
        menuButton.onClick.SetListener( OnMenuElementClicked, toggle );
    }

    private void OnMenuElementClicked()
    {
        BasicScreenController.ShowScreenOfType( screenType );
    }

    private void OnScreenChanged( EScreenType screen_type )
    {
        SetSelected( screen_type == screenType );
    }

    private void SetSelected( bool selected )
    {
        menuText.color = selected ? selectedTextColor : unselectedTextColor;
        menuImage.color = selected ? selectedImageColor : unselectedImageColor;
    }
}
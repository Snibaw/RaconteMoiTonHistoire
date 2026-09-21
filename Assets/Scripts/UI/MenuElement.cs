using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MenuElement : MonoBehaviour
{
    [ SerializeField ] private Button menuButton;
    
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
        if(screenType == EScreenType.PROFILE) ProfileScreenController.Instance.SetUser( UserUtils.Player.Id );
        BasicScreenController.ShowScreenOfType( screenType );
    }

    private void OnScreenChanged( EScreenType screen_type )
    {
        //TODO : Add visual feedback when the screen is active
    }
    
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PopUp : MonoBehaviour
{
    [HideInInspector]
    public UnityEvent onCloseButtonClicked = new UnityEvent();
    
    [ FormerlySerializedAs( "closeButton" ) ]
    [SerializeField]
    private List<Button> closeButtons;
    
    public virtual void Show()
    {
        gameObject.SetActive( true );
        ToggleListeners( true );
    }

    public virtual void Hide()
    {
        ToggleListeners( false );
        gameObject.SetActive( false );
    }
    
    protected virtual void ToggleListeners(bool toggle)
    {
        foreach( Button button in closeButtons )
        {
            button.onClick.SetListener(OnCloseButtonClicked, toggle);
        }
    }

    private void OnCloseButtonClicked()
    {
        onCloseButtonClicked.Invoke();
    }
}

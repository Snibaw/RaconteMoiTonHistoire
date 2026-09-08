using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConfirmationPopUp : PopUp
{
    [ HideInInspector ]
    public UnityEvent onConfirmButtonClicked = new UnityEvent();

    [ SerializeField ] private Button confirmButton;
    [ SerializeField ] private TMP_Text titleText;
    [ SerializeField ] private TMP_Text confirmButtonText;
    [ SerializeField ] private TMP_Text cancelButtonText;

    public void Init( string title = null, string confirmButtonLabel = null, string cancelButtonLabel = null)
    {
        if(title != null) titleText.text = title;
        if(confirmButtonLabel != null) confirmButtonText.text = confirmButtonLabel;
        if(cancelButtonLabel != null) cancelButtonText.text = cancelButtonLabel;
    }

    public override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        confirmButton.onClick.SetListener( OnConfirmButtonClicked, toggle );
    }

    public void ToggleConfirmButton( bool toggle )
    {
        confirmButton.interactable = toggle;
    }

    public override void Show()
    {
        base.Show();
        
        ToggleConfirmButton( true );
    }

    private void OnConfirmButtonClicked()
    {
        onConfirmButtonClicked.Invoke( );
    }
}
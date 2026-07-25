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

    public void Init( string title, string confirmButtonLabel, string cancelButtonLabel )
    {
        titleText.text = title;
        confirmButtonText.text = confirmButtonLabel;
        cancelButtonText.text = cancelButtonLabel;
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
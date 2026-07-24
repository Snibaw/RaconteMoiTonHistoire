using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TextInputPopUp : PopUp
{
    [ HideInInspector ]
    public UnityEvent<string> onConfirmButtonClicked = new UnityEvent<string>();

    [ SerializeField ] private Button confirmButton;
    [ SerializeField ] private TMP_InputField inputField;
    [ SerializeField ] private TMP_Text titleText;
    [ SerializeField ] private TMP_Text placeholderText;
    [ SerializeField ] private TMP_Text confirmButtonText;
    [ SerializeField ] private TMP_Text cancelButtonText;

    public void Init( string title, string placeholder, string confirmButtonLabel, string cancelButtonLabel )
    {
        titleText.text = title;
        placeholderText.text = placeholder;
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

        inputField.text = "";
        ToggleConfirmButton( true );
    }

    private void OnConfirmButtonClicked()
    {
        onConfirmButtonClicked.Invoke( inputField.text );
    }
}
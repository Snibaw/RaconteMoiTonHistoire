using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TextInputPopUp : PopUp
{
    [ HideInInspector ]
    public UnityEvent<List<string>> onConfirmButtonClicked = new UnityEvent<List<string>>();

    [ SerializeField ] private Button confirmButton;
    [ SerializeField ] private TMP_InputField[] inputFields;

    public override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        confirmButton.onClick.SetListener( OnConfirmButtonClicked, toggle );
        
        if( toggle )
        {
            foreach( TMP_InputField inputField in inputFields )
            {
                inputField.onValueChanged.AddListener( ToggleConfirmButtonIfAllInput );
            }
        }
        else
        {
            foreach( TMP_InputField inputField in inputFields )
            {
                inputField.onValueChanged.RemoveListener( ToggleConfirmButtonIfAllInput );
            }
        }

    }

    public void ToggleConfirmButton( bool toggle )
    {
        confirmButton.interactable = toggle;
    }

    public override void Show()
    {
        base.Show();

        foreach( TMP_InputField inputField in inputFields )
        {
            inputField.text = "";
        }
        ToggleConfirmButton( true );
    }

    private void OnConfirmButtonClicked()
    {
        onConfirmButtonClicked.Invoke( new List<string>( inputFields.Select( inputField => inputField.text ) ) );
    }
    
    private void ToggleConfirmButtonIfAllInput(string value)
    {
        ToggleConfirmButton( !inputFields.Any( inputField => string.IsNullOrEmpty( inputField.text ) ) );
    }
}
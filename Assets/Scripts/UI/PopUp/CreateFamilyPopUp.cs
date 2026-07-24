using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CreateFamilyPopUp : PopUp
{
    [HideInInspector]
    public UnityEvent<string> onCreateFamilyButtonClicked = new UnityEvent<string>();
    
    [SerializeField] private Button createFamilyButton;
    [SerializeField] private TMP_InputField familyNameInputField;
    
    
    public override void ToggleListeners(bool toggle)
    {
        base.ToggleListeners(toggle);
        
        createFamilyButton.onClick.SetListener(OnCreateFamilyButtonClicked, toggle);
    }

    public override void Show()
    {
        base.Show();
        
        familyNameInputField.text = "";
    }

    private void OnCreateFamilyButtonClicked()
    {
        onCreateFamilyButtonClicked.Invoke(familyNameInputField.text);
    }
}

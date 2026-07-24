using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FamilyScreenController : BasicScreenController
{
    [SerializeField] private Button createFamilyButton;
    [ SerializeField ] private TMP_Text numberOfFamilyText;
    [ SerializeField ] private CreateFamilyPopUp createFamilyPopUp;
    [Header("Familles")]
    [ SerializeField ] private FamilyRef familyRefPrefab;
    [ SerializeField ] private Transform familiesContainer;
    private List<Family> familiesLastShown = new List<Family>();
    
    public static FamilyScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        RefreshPageIfNeeded();
    }

    private void RefreshPageIfNeeded()
    {
        if( familiesLastShown == FamilyUtils.Families ) return;
        
        familiesLastShown = FamilyUtils.Families;
        CleanContainers();
        CreateFamiliesContainers();
        UpdateNumberOfFamilies();
        createFamilyPopUp.Hide();
    }

    private void UpdateNumberOfFamilies()
    {
        numberOfFamilyText.text = FamilyUtils.Families.Count > 1 ? numberOfFamilyText.text = $"{FamilyUtils.Families.Count} familles" : numberOfFamilyText.text = $"{FamilyUtils.Families.Count} famille";
    }

    private void CleanContainers()
    {
        foreach( Transform child in familiesContainer )
        {
            Destroy( child.gameObject );
        }
    }

    protected override void OnShow()
    {
        base.OnShow();

        RefreshPageIfNeeded();
    }

    private void CreateFamiliesContainers()
    {
        foreach( Family family in FamilyUtils.Families )
        {
            FamilyRef familyRef = Instantiate( familyRefPrefab, familiesContainer );
            familyRef.SetFamily( family );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        
        createFamilyButton.onClick.SetListener( OnCreateFamilyButtonClicked, toggle );
    }
    
    private void OnCreateFamilyButtonClicked()
    {
        ToggleListeners(false);
        createFamilyPopUp.Show();
        createFamilyPopUp.onCreateFamilyButtonClicked.SetListener(OnPopUpCreateFamilyButtonClicked, true);
        createFamilyPopUp.onCloseButtonClicked.SetListener(OnPopUpCloseButtonClicked, true);
    }

    private void OnPopUpCloseButtonClicked()
    {
        createFamilyPopUp.onCreateFamilyButtonClicked.SetListener(OnPopUpCreateFamilyButtonClicked, false);
        createFamilyPopUp.onCloseButtonClicked.SetListener(OnPopUpCloseButtonClicked, false);
        createFamilyPopUp.Hide();
        ToggleListeners(true);
        RefreshPageIfNeeded();
    }

    private async void OnPopUpCreateFamilyButtonClicked( string familyName )
    {
        createFamilyPopUp.ToggleListeners(false);
        try
        {
            await ApiUtils.CreateFamily( familyName );
            await FamilyUtils.FetchPlayersFamilies();
            OnPopUpCloseButtonClicked();
            Debug.Log($"Family '{familyName}' created successfully.");
        }
        catch(Exception ex)
        {
            Debug.LogError($"Failed to create family: {ex.Message}");
            createFamilyPopUp.ToggleListeners(true);
        }
    }
}
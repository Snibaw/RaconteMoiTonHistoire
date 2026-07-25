using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FamilyScreenController : BasicScreenController
{
    [ SerializeField ] private Button createFamilyButton;
    [ SerializeField ] private TMP_Text numberOfFamilyText;
    [ SerializeField ] private TextInputPopUp createFamilyPopUp;
    [ Header( "Familles" ) ]
    [ SerializeField ] private FamilyRef familyRefPrefab;
    [ SerializeField ] private Transform familiesContainer;
    [ Header( "PopUp" ) ]
    [ SerializeField ] private string titleLabel;
    [ SerializeField ] private string placeholderLabel;
    [ SerializeField ] private string confirmButtonLabel;
    [ SerializeField ] private string cancelButtonLabel;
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
        numberOfFamilyText.text = $"{FamilyUtils.Families.Count} " + (FamilyUtils.Families.Count > 1 ? "familles" : "famille");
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
        FamilyRef.familyRefClickedEvent.SetListener( OnFamilyRefClicked, toggle );
    }

    private void OnFamilyRefClicked( Family family )
    {
        FamilyUtils.CurrentFamily = family;
        Show( FamilyDetailScreenController.Instance );
    }

    private void OnCreateFamilyButtonClicked()
    {
        ToggleListeners( false );
        createFamilyPopUp.Init( titleLabel, placeholderLabel, confirmButtonLabel, cancelButtonLabel );
        createFamilyPopUp.Show();
        createFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, true );
        createFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    }

    private void OnPopUpCloseButtonClicked()
    {
        createFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, false );
        createFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
        createFamilyPopUp.Hide();
        ToggleListeners( true );
        RefreshPageIfNeeded();
    }

    private async void OnPopUpConfirmButtonClicked( string familyName )
    {
        createFamilyPopUp.ToggleListeners( false );
        createFamilyPopUp.ToggleConfirmButton( false );

        try
        {
            await ApiUtils.CreateFamily( familyName );
            await FamilyUtils.FetchPlayersFamilies();
            OnPopUpCloseButtonClicked();
            Debug.Log( $"Family '{familyName}' created successfully." );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to create family: {ex.Message}" );
            createFamilyPopUp.ToggleListeners( true );
            createFamilyPopUp.ToggleConfirmButton( true );
        }
    }
}
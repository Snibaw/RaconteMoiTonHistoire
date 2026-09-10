using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FamilyScreenController : BasicScreenController
{
    [ SerializeField ] private Button createFamilyButton;
    [ SerializeField ] private TextInputPopUp createFamilyPopUp;
    [ Header( "Familles" ) ]
    [ SerializeField ] private FamilyRef familyRefPrefab;
    [ SerializeField ] private FamilyInvitationRef familyInvitationRefPrefab;
    [ SerializeField ] private RectTransform familiesContainer;
    private ObjectPool<FamilyRef> familyRefPool;
    private ObjectPool<FamilyInvitationRef> familyInvitationRefPool;
    
    public static FamilyScreenController Instance { get; private set; }
    
    private List<Family> lastShownFamilies = new List<Family>();
    private List<Invitation> lastShownInvitations = new List<Invitation>();

    public override void Init()
    {
        base.Init();
        Instance = this;
        familyRefPool = new ObjectPool<FamilyRef>(familyRefPrefab, familiesContainer);
        familyInvitationRefPool = new ObjectPool<FamilyInvitationRef>(familyInvitationRefPrefab, familiesContainer);

        foreach( Transform familyObject in familiesContainer )
        {
            Destroy( familyObject.gameObject );
        }
        
        RefreshPage();
    }

    private async void RefreshPage()
    {
        createFamilyPopUp.Hide();

        await FamilyUtils.FetchPlayerFamilies();
        await FamilyUtils.FetchIncomingPlayerInvitations();
        // if(lastShownFamilies == FamilyUtils.Families && lastShownInvitations == FamilyUtils.Invitations)
        // {
        //     return;
        // }
        
        CreateFamilyInvitationsContainers();
        CreateFamiliesContainers();
        Utils.RebuildLayout(familiesContainer);
    }

    protected override void OnShow()
    {
        base.OnShow();

        RefreshPage();
    }
    
    private void CreateFamilyInvitationsContainers()
    {
        List<FamilyInvitationRef> invitationRefs = familyInvitationRefPool.Get( FamilyUtils.Invitations.Count );

        for (int i = 0; i < FamilyUtils.Invitations.Count; i++)
        {
            invitationRefs[i].SetFamilyInvitation( FamilyUtils.Invitations[i] );
        }
    }
    
    private void CreateFamiliesContainers()
    {
        List<FamilyRef> familyRefs = familyRefPool.Get( FamilyUtils.Families.Count );

        for (int i = 0; i < FamilyUtils.Families.Count; i++)
        {
            familyRefs[i].SetFamily( FamilyUtils.Families[i] );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        createFamilyButton.onClick.SetListener( OnCreateFamilyButtonClicked, toggle );
        FamilyRef.familyRefClickedEvent.SetListener( OnFamilyRefClicked, toggle );
        FamilyInvitationRef.denyButtonClickedEvent.SetListener( OnFamilyInvitationDenyButtonClicked, toggle );
        FamilyInvitationRef.acceptButtonClickedEvent.SetListener( OnFamilyInvitationAcceptButtonClicked, toggle );
    }

    private void OnFamilyRefClicked( Family family )
    {
        FamilyUtils.CurrentFamily = family;
        Show( FamilyDetailScreenController.Instance );
    }

    private void OnCreateFamilyButtonClicked()
    {
        ToggleListeners( false );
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
        RefreshPage();
    }

    private async void OnFamilyInvitationDenyButtonClicked( Invitation invitation )
    {
        try
        {
            await ApiUtils.DeclineInvitation( invitation.Id );
            await FamilyUtils.FetchIncomingPlayerInvitations();
            RefreshPage();
            Debug.Log( $"Invitation from '{invitation.CircleName}' denied successfully." );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to deny invitation: {ex.Message}" );
        }
    }
    
    private async void OnFamilyInvitationAcceptButtonClicked( Invitation invitation )
    {
        try
        {
            await ApiUtils.AcceptInvitation( invitation.Id );
            await FamilyUtils.FetchPlayerFamilies();
            await FamilyUtils.FetchIncomingPlayerInvitations();
            RefreshPage();
            Debug.Log( $"Invitation from '{invitation.CircleName}' accepted successfully." );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to accept invitation: {ex.Message}" );
        }
    }
    
    private async void OnPopUpConfirmButtonClicked( List<string> familyName )
    {
        createFamilyPopUp.ToggleListeners( false );
        createFamilyPopUp.ToggleConfirmButton( false );
        
        try
        {
            await ApiUtils.CreateFamily( familyName[0] );
            await FamilyUtils.FetchPlayerFamilies();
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
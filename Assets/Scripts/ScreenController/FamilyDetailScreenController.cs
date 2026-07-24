using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FamilyDetailScreenController : BasicScreenController
{
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private TMP_Text familyName;
    [ SerializeField ] private TMP_Text numberOfMembers;
    [ SerializeField ] private Button inviteMemberButton;
    [Header("Delete button")]
    [ SerializeField ] private Button deleteFamilyButton;
    [ SerializeField ] private TMP_Text deleteFamilyText;
    [ SerializeField ] private string deleteFamilyLabel;
    [ SerializeField ] private string leaveFamilyLabel;
    [Header("Members")]
    [ SerializeField ] private MemberRef memberRefPrefab;
    [ SerializeField ] private Transform membersContainer;
    private List<Member> membersLastShown = new List<Member>();
    private bool isOwner;

    public static FamilyDetailScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        RefreshPageIfNeeded();
    }

    private void RefreshPageIfNeeded()
    {
        if( FamilyUtils.CurrentFamily == null ) return;
        if( FamilyUtils.CurrentFamily.Members == null ) return;
        
        isOwner = FamilyUtils.CurrentFamily.OwnerId == PlayerUtils.Player.Id;
        deleteFamilyText.text = isOwner ? deleteFamilyLabel : leaveFamilyLabel;
        
        if( membersLastShown == FamilyUtils.CurrentFamily.Members ) return;

        membersLastShown = FamilyUtils.CurrentFamily.Members;
        CleanContainers();
        CreateMembersContainers();
        UpdateNumberOfMembers();
        //createFamilyPopUp.Hide();
    }

    private void UpdateNumberOfMembers()
    {
        numberOfMembers.text = $"{FamilyUtils.CurrentFamily.Members.Count}" + (FamilyUtils.CurrentFamily.Members.Count > 1 ? "membres" : "membre");
    }

    private void CleanContainers()
    {
        foreach( Transform child in membersContainer )
        {
            Destroy( child.gameObject );
        }
    }

    protected override void OnShow()
    {
        base.OnShow();
        
        RefreshPageIfNeeded();
    }

    private void CreateMembersContainers()
    {
        foreach( Member member in FamilyUtils.CurrentFamily.Members )
        {
            MemberRef memberRef = Instantiate( memberRefPrefab, membersContainer );
            memberRef.SetMember( member, isOwner, PlayerUtils.Player.Id == member.Id);
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        inviteMemberButton.onClick.SetListener( OnInviteMemberButtonClicked, toggle );
    }

    private void OnInviteMemberButtonClicked()
    {
        ToggleListeners( false );
        // createFamilyPopUp.Show();
        // createFamilyPopUp.onCreateFamilyButtonClicked.SetListener( OnPopUpCreateFamilyButtonClicked, true );
        // createFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    }

    private void OnPopUpCloseButtonClicked()
    {
        // createFamilyPopUp.onCreateFamilyButtonClicked.SetListener( OnPopUpCreateFamilyButtonClicked, false );
        // createFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
        // createFamilyPopUp.Hide();
        ToggleListeners( true );
        RefreshPageIfNeeded();
    }

    private async void OnPopUpCreateFamilyButtonClicked( string familyName )
    {
        //createFamilyPopUp.ToggleListeners( false );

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
            //createFamilyPopUp.ToggleListeners( true );
        }
    }
}
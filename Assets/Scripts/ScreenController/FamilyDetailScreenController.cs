using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FamilyDetailScreenController : BasicScreenController
{
    [ SerializeField ] private Button returnButton;
    [ SerializeField ] private TMP_Text familyName;
    [ SerializeField ] private TMP_Text numberOfMembers;
    [ SerializeField ] private Button inviteMemberButton;
    [ Header( "Delete button" ) ]
    [ SerializeField ] private Button deleteFamilyButton;
    [ SerializeField ] private TMP_Text deleteFamilyText;
    [ SerializeField ] private string deleteFamilyLabel;
    [ SerializeField ] private string leaveFamilyLabel;
    [ Header( "Members" ) ]
    [ SerializeField ] private MemberRef memberRefPrefab;
    [ SerializeField ] private Transform membersContainer;
    [Header("PopUp")]
    [ SerializeField ] private TextInputPopUp textInputPopUp;
    [ SerializeField ] private ConfirmationPopUp confirmationPopUp;
    [ Header( "Invite Member PopUp" ) ]
    [ SerializeField ] private string inviteMemberTitleLabel;
    [ SerializeField ] private string inviteMemberPlaceholderLabel;
    [ SerializeField ] private string inviteMemberConfirmButtonLabel;
    [ SerializeField ] private string inviteMemberCancelButtonLabel;
    [ Header( "Delete Family PopUp" ) ]
    [ SerializeField ] private string deleteFamilyTitleLabel;
    [ SerializeField ] private string leaveFamilyTitleLabel;
    [ SerializeField ] private string deleteFamilyConfirmButtonLabel;
    [ SerializeField ] private string deleteFamilyCancelButtonLabel;
    [ Header( "Remove Member PopUp" ) ]
    [ SerializeField ] private string removeMemberTitleLabel;
    [ SerializeField ] private string removeMemberConfirmButtonLabel;
    [ SerializeField ] private string removeMemberCancelButtonLabel;
    private Family familyLastShown = new Family();
    private bool isOwner;

    public static FamilyDetailScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        RefreshPageIfNeeded();
        textInputPopUp.Hide();
        confirmationPopUp.Hide();
    }

    private void RefreshPageIfNeeded()
    {
        if( FamilyUtils.CurrentFamily == null ) return;

        familyName.text = FamilyUtils.CurrentFamily.Name;

        if( FamilyUtils.CurrentFamily.Members == null )
        {
            CleanContainers();
            return;
        }

        isOwner = FamilyUtils.CurrentFamily.OwnerId == PlayerUtils.Player.Id;
        deleteFamilyText.text = isOwner ? deleteFamilyLabel : leaveFamilyLabel;

        if( familyLastShown == FamilyUtils.CurrentFamily ) return;

        familyLastShown = FamilyUtils.CurrentFamily;
        CleanContainers();
        CreateMembersContainers();
        UpdateNumberOfMembers();
    }

    private void UpdateNumberOfMembers()
    {
        numberOfMembers.text = $"{FamilyUtils.CurrentFamily.Members.Count} " + ( FamilyUtils.CurrentFamily.Members.Count > 1 ? "membres" : "membre" );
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
            memberRef.SetMember( member, isOwner, PlayerUtils.Player.Id == member.Id );
        }
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        inviteMemberButton.onClick.SetListener( OnInviteMemberButtonClicked, toggle );
        deleteFamilyButton.onClick.SetListener( OnDeleteFamilyButtonClicked, toggle );
        MemberRef.removeMemberRefClickedEvent.SetListener( OnRemoveMemberRefClicked, toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
    }
    
    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }

    private void OnRemoveMemberRefClicked( Member member )
    {
        ToggleListeners( false );
        confirmationPopUp.Init( string.Format( removeMemberTitleLabel, member.Firstname + " " + member.Lastname, FamilyUtils.CurrentFamily.Name), removeMemberConfirmButtonLabel, removeMemberCancelButtonLabel );
        confirmationPopUp.Show();
        confirmationPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( member ), true );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, true );
    }
    
    private void OnPopUpRemoveMemberCloseButtonClicked()
    {
        confirmationPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( null ), false );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, false );
        confirmationPopUp.Hide();
        ToggleListeners( true );
    }

    private async void OnPopUpRemoveMemberButtonClicked(Member member)
    {
        confirmationPopUp.ToggleListeners( false );
        confirmationPopUp.ToggleConfirmButton( false );

        try
        {
            await ApiUtils.RemoveMember(FamilyUtils.CurrentFamily.Id, member.Id);
            await ApiUtils.GetPlayerFamilies();
            Debug.Log( $"Member '{member.Id}' removed from family '{FamilyUtils.CurrentFamily.Id}'." );
            OnPopUpRemoveMemberCloseButtonClicked();
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to remove member '{member.Id}' from family '{FamilyUtils.CurrentFamily.Id}': {ex.Message}" );
            textInputPopUp.ToggleListeners( true );
            textInputPopUp.ToggleConfirmButton( true );
        }
    }
    
    private void OnDeleteFamilyButtonClicked()
    {
        ToggleListeners( false );
        string titleText = isOwner ? deleteFamilyTitleLabel : leaveFamilyTitleLabel;
        confirmationPopUp.Init( string.Format(titleText, FamilyUtils.CurrentFamily.Name), deleteFamilyConfirmButtonLabel, deleteFamilyCancelButtonLabel );
        confirmationPopUp.Show();
        confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpDeleteFamilyButtonClicked, true );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpDeleteFamilyCloseButtonClicked, true );
    }

    private void OnPopUpDeleteFamilyCloseButtonClicked()
    {
        confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpDeleteFamilyButtonClicked, false );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpDeleteFamilyCloseButtonClicked, false );
        confirmationPopUp.Hide();
        ToggleListeners( true );
    }

    private async void OnPopUpDeleteFamilyButtonClicked()
    {
        confirmationPopUp.ToggleListeners( false );
        confirmationPopUp.ToggleConfirmButton( false );

        try
        {
           // TODO : ajouter le fait de quitter une famille
           if( isOwner )
           {
               await ApiUtils.DeleteFamily(FamilyUtils.CurrentFamily.Id);
           }
           Debug.Log( $"Family '{FamilyUtils.CurrentFamily.Id}' deleted." );
           OnPopUpDeleteFamilyCloseButtonClicked();
           FamilyUtils.CurrentFamily = null;
           Show( FamilyScreenController.Instance );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to delete family: {ex.Message}" );
            textInputPopUp.ToggleListeners( true );
            textInputPopUp.ToggleConfirmButton( true );
        }
    }

    private void OnInviteMemberButtonClicked()
    {
        ToggleListeners( false );
        textInputPopUp.Init( string.Format(inviteMemberTitleLabel, FamilyUtils.CurrentFamily.Name), inviteMemberPlaceholderLabel, inviteMemberConfirmButtonLabel, inviteMemberCancelButtonLabel );
        textInputPopUp.Show();
        textInputPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteMemberButtonClicked, true );
        textInputPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteMemberCloseButtonClicked, true );
    }

    private void OnPopUpInviteMemberCloseButtonClicked()
    {
        textInputPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteMemberButtonClicked, false );
        textInputPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteMemberCloseButtonClicked, false );
        textInputPopUp.Hide();
        ToggleListeners( true );
    }

    private async void OnPopUpInviteMemberButtonClicked( string memberId )
    {
        textInputPopUp.ToggleListeners( false );
        textInputPopUp.ToggleConfirmButton( false );

        try
        {
            int userId = int.Parse( memberId );
            bool invited = await ApiUtils.InviteMember( FamilyUtils.CurrentFamily.Id, userId );

            if( !invited )
            {
                textInputPopUp.ToggleListeners( true );
                textInputPopUp.ToggleConfirmButton( true );
                return;
            }

            await FamilyUtils.FetchPlayersFamilies();
            OnPopUpInviteMemberCloseButtonClicked();
            Debug.Log( $"Member '{memberId}' added successfully." );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Error inviting member '{memberId}': {ex.Message}" );
            textInputPopUp.ToggleListeners( true );
            textInputPopUp.ToggleConfirmButton( true );
        }
    }
}
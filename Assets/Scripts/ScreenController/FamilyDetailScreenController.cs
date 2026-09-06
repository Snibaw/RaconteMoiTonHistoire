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
    [ SerializeField ] private TMP_Text numberOfPagesWritten;
    [ SerializeField ] private TMP_Text numberOfDaysSinceCreation;
    [ Header( "Main buttons" ) ]
    [ SerializeField ] private Button inviteMemberButton;
    [ SerializeField ] private Button quitFamilyButton;
    [ Header("Menu")]
    [SerializeField] private Button souvenirMenuButton;
    [SerializeField] private Image souvenirMenuImage;
    [SerializeField] private Button memberMenuButton;
    [SerializeField] private Image memberMenuImage;
    [ Header( "Souvenirs" ) ]
    [SerializeField] private GameObject[] activeWhenSouvenirMenuActive;
    [ SerializeField ] private AnswerSearchRef answerRefPrefab;
    [ SerializeField ] private RectTransform souvenirsContainer;
    [ Header( "Members" ) ]
    [SerializeField] private GameObject[] activeWhenMemberMenuActive;
    [ SerializeField ] private MemberRef memberRefPrefab;
    [ SerializeField ] private RectTransform membersContainer;
    
    private Family familyLastShown = new Family();
    private bool isOwner;

    public static FamilyDetailScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        RefreshPageIfNeeded();
        ToggleSouvenirMenu( true );
        // textInputPopUp.Hide();
        // confirmationPopUp.Hide();
    }

    private void RefreshPageIfNeeded()
    {
        if( FamilyUtils.CurrentFamily == null ) return;

        familyName.text = FamilyUtils.CurrentFamily.Name;
        

        if( FamilyUtils.CurrentFamily.Members == null )
        {
            numberOfMembers.text = "0";
            numberOfPagesWritten.text = "0";
            numberOfDaysSinceCreation.text = "0";
            CleanContainers();
            return;
        }
        
        isOwner = FamilyUtils.CurrentFamily.OwnerId == UserUtils.Player.Id;
        numberOfMembers.text = FamilyUtils.CurrentFamily.Members?.Count.ToString();
        numberOfPagesWritten.text = QuestionUtils.GetTotalNumberOfAnswersInFamily( FamilyUtils.CurrentFamily ).ToString();
        numberOfDaysSinceCreation.text = "999";

        if( familyLastShown == FamilyUtils.CurrentFamily ) return;

        familyLastShown = FamilyUtils.CurrentFamily;

        CleanContainers();
        CreateSouvenirsContainers();
        CreateMembersContainers();
        ToggleSouvenirMenu( true );
    }

    private void CleanContainers()
    {
        foreach( Transform child in souvenirsContainer )
        {
            Destroy(child.gameObject);
        }
        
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

    private void CreateSouvenirsContainers()
    {
        List<Answer> answersInFamily = QuestionUtils.GetLatestAnswersInFamily( FamilyUtils.CurrentFamily, 20 );
        
        foreach( Answer answer in answersInFamily )
        {
            AnswerSearchRef answerRef = Instantiate( answerRefPrefab, souvenirsContainer );
            answerRef.SetAnswer( answer );
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate( souvenirsContainer);
    }
    
    private void CreateMembersContainers()
    {
        foreach( Member member in FamilyUtils.CurrentFamily.Members )
        {
            MemberRef memberRef = Instantiate( memberRefPrefab, membersContainer );
            memberRef.SetMember( member, isOwner, UserUtils.Player.Id == member.id );
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate( membersContainer);
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        // inviteMemberButton.onClick.SetListener( OnInviteMemberButtonClicked, toggle );
        // quitFamilyButton.onClick.SetListener( OnDeleteFamilyButtonClicked, toggle );
        // MemberRef.removeMemberRefClickedEvent.SetListener( OnRemoveMemberRefClicked, toggle );
        returnButton.onClick.SetListener( OnReturnButtonClicked, toggle );
        souvenirMenuButton.onClick.SetListener( OnSouvenirMenuButtonClicked, toggle );
        memberMenuButton.onClick.SetListener( OnMemberMenuButtonClicked, toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
    }
    
    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        NavigationUtils.CurrentCategory = question.Category;
        NavigationUtils.SetNavigationType( navigation_type );
        Show( QuestionScreenController.Instance );
    }

    private void OnMemberMenuButtonClicked()
    {
        ToggleSouvenirMenu( false );
    }

    private void OnSouvenirMenuButtonClicked()
    {
        ToggleSouvenirMenu( true );
    }

    private void ToggleSouvenirMenu( bool enable )
    {
        souvenirMenuImage.enabled = enable;
        memberMenuImage.enabled = !enable;
        
        foreach( GameObject obj in activeWhenSouvenirMenuActive )
        {
            obj.SetActive( enable );
        }
        
        foreach( GameObject obj in activeWhenMemberMenuActive )
        {
            obj.SetActive( !enable );
        }
    }

    private void OnReturnButtonClicked()
    {
        ShowLastScreen();
    }

    // private void OnRemoveMemberRefClicked( Member member )
    // {
    //     ToggleListeners( false );
    //     confirmationPopUp.Init( string.Format( removeMemberTitleLabel, member.Firstname + " " + member.Lastname, FamilyUtils.CurrentFamily.Name), removeMemberConfirmButtonLabel, removeMemberCancelButtonLabel );
    //     confirmationPopUp.Show();
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( member ), true );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, true );
    // }
    //
    // private void OnPopUpRemoveMemberCloseButtonClicked()
    // {
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( null ), false );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, false );
    //     confirmationPopUp.Hide();
    //     ToggleListeners( true );
    // }
    //
    // private async void OnPopUpRemoveMemberButtonClicked(Member member)
    // {
    //     confirmationPopUp.ToggleListeners( false );
    //     confirmationPopUp.ToggleConfirmButton( false );
    //
    //     try
    //     {
    //         await ApiUtils.RemoveMember(FamilyUtils.CurrentFamily.Id, member.Id);
    //         await ApiUtils.GetPlayerFamilies();
    //         Debug.Log( $"Member '{member.Id}' removed from family '{FamilyUtils.CurrentFamily.Id}'." );
    //         OnPopUpRemoveMemberCloseButtonClicked();
    //     }
    //     catch( Exception ex )
    //     {
    //         Debug.LogError( $"Failed to remove member '{member.Id}' from family '{FamilyUtils.CurrentFamily.Id}': {ex.Message}" );
    //         textInputPopUp.ToggleListeners( true );
    //         textInputPopUp.ToggleConfirmButton( true );
    //     }
    // }
    //
    // private void OnDeleteFamilyButtonClicked()
    // {
    //     ToggleListeners( false );
    //     string titleText = isOwner ? deleteFamilyTitleLabel : leaveFamilyTitleLabel;
    //     confirmationPopUp.Init( string.Format(titleText, FamilyUtils.CurrentFamily.Name), deleteFamilyConfirmButtonLabel, deleteFamilyCancelButtonLabel );
    //     confirmationPopUp.Show();
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpDeleteFamilyButtonClicked, true );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpDeleteFamilyCloseButtonClicked, true );
    // }
    //
    // private void OnPopUpDeleteFamilyCloseButtonClicked()
    // {
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpDeleteFamilyButtonClicked, false );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpDeleteFamilyCloseButtonClicked, false );
    //     confirmationPopUp.Hide();
    //     ToggleListeners( true );
    // }
    //
    // private async void OnPopUpDeleteFamilyButtonClicked()
    // {
    //     confirmationPopUp.ToggleListeners( false );
    //     confirmationPopUp.ToggleConfirmButton( false );
    //
    //     try
    //     {
    //        // TODO : ajouter le fait de quitter une famille
    //        if( isOwner )
    //        {
    //            await ApiUtils.DeleteFamily(FamilyUtils.CurrentFamily.Id);
    //        }
    //        Debug.Log( $"Family '{FamilyUtils.CurrentFamily.Id}' deleted." );
    //        OnPopUpDeleteFamilyCloseButtonClicked();
    //        FamilyUtils.CurrentFamily = null;
    //        Show( FamilyScreenController.Instance );
    //     }
    //     catch( Exception ex )
    //     {
    //         Debug.LogError( $"Failed to delete family: {ex.Message}" );
    //         textInputPopUp.ToggleListeners( true );
    //         textInputPopUp.ToggleConfirmButton( true );
    //     }
    // }
    //
    // private void OnInviteMemberButtonClicked()
    // {
    //     ToggleListeners( false );
    //     textInputPopUp.Init( string.Format(inviteMemberTitleLabel, FamilyUtils.CurrentFamily.Name), inviteMemberPlaceholderLabel, inviteMemberConfirmButtonLabel, inviteMemberCancelButtonLabel );
    //     textInputPopUp.Show();
    //     textInputPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteMemberButtonClicked, true );
    //     textInputPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteMemberCloseButtonClicked, true );
    // }
    //
    // private void OnPopUpInviteMemberCloseButtonClicked()
    // {
    //     textInputPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteMemberButtonClicked, false );
    //     textInputPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteMemberCloseButtonClicked, false );
    //     textInputPopUp.Hide();
    //     ToggleListeners( true );
    // }
    //
    // private async void OnPopUpInviteMemberButtonClicked( string memberId )
    // {
    //     textInputPopUp.ToggleListeners( false );
    //     textInputPopUp.ToggleConfirmButton( false );
    //
    //     try
    //     {
    //         int userId = int.Parse( memberId );
    //         bool invited = await ApiUtils.InviteMember( FamilyUtils.CurrentFamily.Id, userId );
    //
    //         if( !invited )
    //         {
    //             textInputPopUp.ToggleListeners( true );
    //             textInputPopUp.ToggleConfirmButton( true );
    //             return;
    //         }
    //
    //         await FamilyUtils.FetchPlayersFamilies();
    //         OnPopUpInviteMemberCloseButtonClicked();
    //         Debug.Log( $"Member '{memberId}' added successfully." );
    //     }
    //     catch( Exception ex )
    //     {
    //         Debug.LogError( $"Error inviting member '{memberId}': {ex.Message}" );
    //         textInputPopUp.ToggleListeners( true );
    //         textInputPopUp.ToggleConfirmButton( true );
    //     }
    // }
}
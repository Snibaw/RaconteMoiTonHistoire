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
    [ SerializeField ] private Button inviteInFamilyButton;
    [ SerializeField ] private Button leaveFamilyButton;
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
    [SerializeField] private string removeMemberTitleLabel = "Supprimer {0} de la famille ?";
    [ Header( "PopUps" ) ]
    [ SerializeField ] private ConfirmationPopUp leaveFamilyPopUp;
    [ SerializeField ] private ConfirmationPopUp removeMemberPopUp;
    [ SerializeField ] private TextInputPopUp inviteInFamilyPopUp;
    
    private Family familyLastShown = new Family();
    private bool isOwner;

    public static FamilyDetailScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;
        RefreshPageIfNeeded();
        ToggleSouvenirMenu( true );
        
        leaveFamilyPopUp.Hide();
        inviteInFamilyPopUp.Hide();
        removeMemberPopUp.Hide();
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

        inviteInFamilyButton.onClick.SetListener( OnInviteInFamilyButtonClicked, toggle );
        leaveFamilyButton.onClick.SetListener( OnLeaveFamilyButtonClicked, toggle );
        MemberRef.removeMemberRefClickedEvent.SetListener( OnRemoveMemberRefClicked, toggle );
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

    private void OnRemoveMemberRefClicked( Member member )
    {
        ToggleListeners( false );
        removeMemberPopUp.Init( string.Format( removeMemberTitleLabel, member.firstname + " " + member.lastname) );
        removeMemberPopUp.Show();
        removeMemberPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( member ), true );
        removeMemberPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, true );
    }
    
    private void OnPopUpRemoveMemberCloseButtonClicked()
    {
        removeMemberPopUp.onConfirmButtonClicked.SetListener( ( ) => OnPopUpRemoveMemberButtonClicked( null ), false );
        removeMemberPopUp.onCloseButtonClicked.SetListener( OnPopUpRemoveMemberCloseButtonClicked, false );
        removeMemberPopUp.Hide();
        ToggleListeners( true );
    }
    
    private async void OnPopUpRemoveMemberButtonClicked(Member member)
    {
        removeMemberPopUp.ToggleListeners( false );
        removeMemberPopUp.ToggleConfirmButton( false );
    
        try
        {
            if( !await ApiUtils.RemoveMember( FamilyUtils.CurrentFamily.Id, member.id ) )
            {
                Debug.LogError( $"Failed to remove member '{member.id}' from family '{FamilyUtils.CurrentFamily.Id}" );
                removeMemberPopUp.ToggleListeners( true );
                removeMemberPopUp.ToggleConfirmButton( true );
                return;
            }
            await ApiUtils.GetPlayerFamilies();
            Debug.Log( $"Member '{member.id}' removed from family '{FamilyUtils.CurrentFamily.Id}'." );
            OnPopUpRemoveMemberCloseButtonClicked();
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to remove member '{member.id}' from family '{FamilyUtils.CurrentFamily.Id}': {ex.Message}" );
            removeMemberPopUp.ToggleListeners( true );
            removeMemberPopUp.ToggleConfirmButton( true );
        }
    }
    
    private void OnLeaveFamilyButtonClicked()
    {
        ToggleListeners( false );
        leaveFamilyPopUp.Show();
        leaveFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpLeaveFamilyButtonClicked, true );
        leaveFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpLeaveFamilyCloseButtonClicked, true );
    }
    
    private void OnPopUpLeaveFamilyCloseButtonClicked()
    {
        leaveFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpLeaveFamilyButtonClicked, false );
        leaveFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpLeaveFamilyCloseButtonClicked, false );
        leaveFamilyPopUp.Hide();
        ToggleListeners( true );
    }
    
    private async void OnPopUpLeaveFamilyButtonClicked()
    {
        leaveFamilyPopUp.ToggleListeners( false );
        leaveFamilyPopUp.ToggleConfirmButton( false );
    
        try
        {
            if( !await ApiUtils.LeaveFamily( FamilyUtils.CurrentFamily.Id ) )
            {
                Debug.LogError( $"Failed to leave family: {FamilyUtils.CurrentFamily.Id}" );
                leaveFamilyPopUp.ToggleListeners( true );
                leaveFamilyPopUp.ToggleConfirmButton( true );
                return;
            }
            
            FamilyUtils.CurrentFamily = null;
            Show( FamilyScreenController.Instance );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to leave family: {ex.Message}" );
            leaveFamilyPopUp.ToggleListeners( true );
            leaveFamilyPopUp.ToggleConfirmButton( true );
        }
    }
    
    private void OnInviteInFamilyButtonClicked()
    {
        ToggleListeners( false );
        inviteInFamilyPopUp.Show();
        inviteInFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteInFamilyButtonClicked, true );
        inviteInFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteInFamilyCloseButtonClicked, true );
    }
    
    private void OnPopUpInviteInFamilyCloseButtonClicked()
    {
        inviteInFamilyPopUp.onConfirmButtonClicked.SetListener( OnPopUpInviteInFamilyButtonClicked, false );
        inviteInFamilyPopUp.onCloseButtonClicked.SetListener( OnPopUpInviteInFamilyCloseButtonClicked, false );
        inviteInFamilyPopUp.Hide();
        ToggleListeners( true );
    }
    
    private async void OnPopUpInviteInFamilyButtonClicked( List<string> memberId )
    {
        inviteInFamilyPopUp.ToggleListeners( false );
        inviteInFamilyPopUp.ToggleConfirmButton( false );
    
        try
        {
            int userId = int.Parse( memberId[0] );
    
            if( !await ApiUtils.InviteInFamily( FamilyUtils.CurrentFamily.Id, userId ) )
            {
                Debug.LogError( $"Failed to invite member '{memberId[0]}' in family: {FamilyUtils.CurrentFamily.Id}" );
                inviteInFamilyPopUp.ToggleListeners( true );
                inviteInFamilyPopUp.ToggleConfirmButton( true );
                return;
            }
    
            await FamilyUtils.FetchPlayersFamilies();
            OnPopUpInviteInFamilyCloseButtonClicked();
            Debug.Log( $"Member '{memberId[0]}' invited successfully." );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Error inviting member '{memberId[0]}': {ex.Message}" );
            inviteInFamilyPopUp.ToggleListeners( true );
            inviteInFamilyPopUp.ToggleConfirmButton( true );
        }
    }
}
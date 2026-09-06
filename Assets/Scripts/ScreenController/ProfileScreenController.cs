using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileScreenController : BasicScreenController
{
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private RectTransform nameParent;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text idText;
    [ Header( "Stats" ) ]
    [ SerializeField ] private TMP_Text numberOfPagesWritten;
    [ SerializeField ] private TMP_Text numberOfFamilies;
    [ SerializeField ] private TMP_Text numberOfDaysSinceCreation;
    [ Header( "Souvenirs" ) ]
    [ SerializeField ] private AnswerSearchRef answerRefPrefab;
    [ SerializeField ] private RectTransform souvenirsContainer;
    [ Header( "Rename PopUp" ) ]
    [ SerializeField ] private Button renameButton;
    [ SerializeField ] private TextInputPopUp renamePopUp;

    public static ProfileScreenController Instance { get; private set; }
    private string nameLastShown;

    public override void Init()
    {
        base.Init();
        Instance = this;
    }
    
    protected override void OnShow()
    {
        base.OnShow();

        RefreshPageIfNeeded();
    }

    private void RefreshPageIfNeeded()
    {
        renamePopUp.Hide();

        UserUtils.SetPlayerText( nameText, avatarText );
        
        idText.text = $"Id : {UserUtils.Player.Id}";
        
        numberOfPagesWritten.text = QuestionUtils.GetTotalPlayerAnswers().ToString();
        numberOfFamilies.text = FamilyUtils.Families.Count.ToString();
        numberOfDaysSinceCreation.text = "999";
        
        CleanContainers();
        CreateSouvenirsContainers();
        
        LayoutRebuilder.ForceRebuildLayoutImmediate( nameParent);
        
        // //TODO show Icon
        // RefreshNotificationDisplay();
    }
    
    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );
        QuestionButton.questionButtonClickedEvent.SetListener( OnQuestionButtonClicked, toggle );
        renameButton.onClick.SetListener( OnRenameButtonClicked, toggle );
        // notificationButton.onClick.SetListener( OnNotificationButtonClicked, toggle );
        // disconnectButton.onClick.SetListener( OnDisconnectButtonClicked, toggle );
        // supportButton.onClick.SetListener( OnSupportButtonClicked, toggle );
        // conditionButton.onClick.SetListener( OnConditionButtonClicked, toggle );
    }

    private void OnQuestionButtonClicked( Question question, EQuestionNavigationType navigation_type )
    {
        NavigationUtils.CurrentQuestion = question;
        NavigationUtils.CurrentCategory = question.Category;
        NavigationUtils.SetNavigationType( navigation_type );
        Show( QuestionScreenController.Instance );
    }
    
    private void CleanContainers()
    {
        foreach( Transform child in souvenirsContainer )
        {
            Destroy(child.gameObject);
        }
    }

    private void CreateSouvenirsContainers()
    {
        List<Answer> answers = QuestionUtils.GetLatestAnswersWithUserId( UserUtils.Player.Id, 20 );
        
        foreach( Answer answer in answers )
        {
            AnswerSearchRef answerRef = Instantiate( answerRefPrefab, souvenirsContainer );
            answerRef.SetAnswer( answer );
        }
        
        LayoutRebuilder.ForceRebuildLayoutImmediate(souvenirsContainer);
    }
    
    private void OnRenameButtonClicked()
    {
        ToggleListeners( false );
        renamePopUp.Show();
        renamePopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, true );
        renamePopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    }
    
    private void OnPopUpCloseButtonClicked()
    {
        renamePopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, false );
        renamePopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
        renamePopUp.Hide();
        ToggleListeners( true );
        RefreshPageIfNeeded();
    }
    
    private async void OnPopUpConfirmButtonClicked( List<string> newName )
    {
        renamePopUp.ToggleListeners( false );
        renamePopUp.ToggleConfirmButton(false);
        
        try
        {
            UserDto newPlayer = await ApiUtils.RenamePlayer( newName[0], newName[1] );
            await UserUtils.FetchPlayer();
            OnPopUpCloseButtonClicked();
            Debug.Log( $"Player renamed to {newPlayer.firstname} {newPlayer.lastname}" );
        }
        catch( Exception ex )
        {
            Debug.LogError( $"Failed to rename player: {ex.Message}" );
            renamePopUp.ToggleListeners( true );
            renamePopUp.ToggleConfirmButton( true );
        }
    }

    // private void RefreshNotificationDisplay()
    // {
    //     bool notificationsEnabled = NotificationUtils.AreNotificationsEnabled();
    //     notificationImage.sprite = notificationsEnabled ? notificationOnSprite : notificationOffSprite;
    //     notificationOnPill.SetActive( notificationsEnabled );
    //     notificationOffPill.SetActive( !notificationsEnabled );
    // }

    // private void OnNotificationButtonClicked()
    // {
    //     NotificationUtils.ToggleNotifications();
    //     RefreshNotificationDisplay();
    // }
    //
    // private void OnConditionButtonClicked()
    // {
    //     //TODO : Add real link
    //     Application.OpenURL( "https://www.youtube.com/watch?v=dQw4w9WgXcQ&list=RDdQw4w9WgXcQ" );
    // }
    //
    // private void OnSupportButtonClicked()
    // {
    //     string email = "snibaw@gmail.com";
    //     string subject = Uri.EscapeDataString( "[SUPPORT RMTH] : Sujet de la demande" );
    //     string mailto = $"mailto:{email}?subject={subject}";
    //     Application.OpenURL( mailto );
    // }
    //
    // private void OnDisconnectButtonClicked()
    // {
    //     ToggleListeners( false );
    //     confirmationPopUp.Init( titleLabel, confirmButtonLabel, cancelButtonLabel );
    //     confirmationPopUp.Show();
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, true );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    // }
    //
    // private void OnPopUpCloseButtonClicked()
    // {
    //     confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, false );
    //     confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
    //     confirmationPopUp.Hide();
    //     ToggleListeners( true );
    // }
    //
    // private async void OnPopUpConfirmButtonClicked()
    // {
    //     confirmationPopUp.ToggleListeners( false );
    //     confirmationPopUp.ToggleConfirmButton( false );
    //
    //     try
    //     {
    //         // TODO : deconnecter l'utilisateur
    //         OnPopUpCloseButtonClicked();
    //         Debug.Log( "User disconnected !" );
    //     }
    //     catch( Exception ex )
    //     {
    //         Debug.LogError( "Error while disconnecting user : " + ex.Message );
    //         confirmationPopUp.ToggleListeners( true );
    //         confirmationPopUp.ToggleConfirmButton( true );
    //     }
    // }
}
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileScreenController : BasicScreenController
{
    [ SerializeField ] private Image userIcon;
    [ SerializeField ] private TMP_Text userNameText;
    [ SerializeField ] private TMP_Text userMailText;
    [ SerializeField ] private TMP_Text userIdText;
    [ Header( "Notification" ) ]
    [ SerializeField ] private Button notificationButton;
    [ SerializeField ] private Image notificationImage;
    [ SerializeField ] private Sprite notificationOnSprite;
    [ SerializeField ] private Sprite notificationOffSprite;
    [ SerializeField ] private GameObject notificationOnPill;
    [ SerializeField ] private GameObject notificationOffPill;
    [Header("Other buttons")]
    [ SerializeField ] private Button supportButton;
    [ SerializeField ] private Button conditionButton;
    [ SerializeField ] private Button disconnectButton;
    [ Header( "PopUp" ) ]
    [ SerializeField ] private ConfirmationPopUp confirmationPopUp;
    [ SerializeField ] private string titleLabel;
    [ SerializeField ] private string confirmButtonLabel;
    [ SerializeField ] private string cancelButtonLabel;

    public static ProfileScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;

        RefreshPage();
    }

    private void RefreshPage()
    {
        userNameText.text = PlayerUtils.Player.GetPlayerFullName();
        userMailText.text = PlayerUtils.Player.Email;
        userIdText.text = "Id : " + PlayerUtils.Player.Id;
        //TODO show Icon
        RefreshNotificationDisplay();
    }

    private void RefreshNotificationDisplay()
    {
        bool notificationsEnabled = NotificationUtils.AreNotificationsEnabled();
        notificationImage.sprite = notificationsEnabled ? notificationOnSprite : notificationOffSprite;
        notificationOnPill.SetActive( notificationsEnabled );
        notificationOffPill.SetActive( !notificationsEnabled );
    }

    protected override void ToggleListeners( bool toggle )
    {
        base.ToggleListeners( toggle );

        notificationButton.onClick.SetListener( OnNotificationButtonClicked, toggle );
        disconnectButton.onClick.SetListener( OnDisconnectButtonClicked, toggle );
        supportButton.onClick.SetListener( OnSupportButtonClicked, toggle );
        conditionButton.onClick.SetListener( OnConditionButtonClicked, toggle );
    }

    private void OnNotificationButtonClicked()
    {
        NotificationUtils.ToggleNotifications();
        RefreshNotificationDisplay();
    }

    private void OnConditionButtonClicked()
    {
        //TODO : Add real link
        Application.OpenURL( "https://www.youtube.com/watch?v=dQw4w9WgXcQ&list=RDdQw4w9WgXcQ" );
    }

    private void OnSupportButtonClicked()
    {
        string email = "snibaw@gmail.com";
        string subject = Uri.EscapeDataString( "[SUPPORT RMTH] : Sujet de la demande" );
        string mailto = $"mailto:{email}?subject={subject}";
        Application.OpenURL( mailto );
    }

    private void OnDisconnectButtonClicked()
    {
        ToggleListeners( false );
        confirmationPopUp.Init( titleLabel, confirmButtonLabel, cancelButtonLabel );
        confirmationPopUp.Show();
        confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, true );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, true );
    }

    private void OnPopUpCloseButtonClicked()
    {
        confirmationPopUp.onConfirmButtonClicked.SetListener( OnPopUpConfirmButtonClicked, false );
        confirmationPopUp.onCloseButtonClicked.SetListener( OnPopUpCloseButtonClicked, false );
        confirmationPopUp.Hide();
        ToggleListeners( true );
    }

    private async void OnPopUpConfirmButtonClicked()
    {
        confirmationPopUp.ToggleListeners( false );
        confirmationPopUp.ToggleConfirmButton( false );

        try
        {
            // TODO : deconnecter l'utilisateur
            OnPopUpCloseButtonClicked();
            Debug.Log( "User disconnected !" );
        }
        catch( Exception ex )
        {
            Debug.LogError( "Error while disconnecting user : " + ex.Message );
            confirmationPopUp.ToggleListeners( true );
            confirmationPopUp.ToggleConfirmButton( true );
        }
    }
}
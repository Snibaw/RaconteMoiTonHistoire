using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FamilyInvitationRef : MonoBehaviour
{
    [ SerializeField ] private Button denyButton;
    [ SerializeField ] private Button acceptButton;
    [ SerializeField ] private TMP_Text familyNameText;
    [ SerializeField ] private TMP_Text invitationMessageText;
    [ SerializeField ] private string invitationMessagePattern = "invité(e) par {0}";

    public static readonly UnityEvent<Invitation> denyButtonClickedEvent = new UnityEvent<Invitation>();
    public static readonly UnityEvent<Invitation> acceptButtonClickedEvent = new UnityEvent<Invitation>();

    private Invitation currentInvitation;

    private void Start()
    {
        denyButton.onClick.SetListener( OnDenyButtonClicked, true );
        acceptButton.onClick.SetListener( OnAcceptButtonClicked, true );
    }

    private void OnDenyButtonClicked()
    {
        denyButtonClickedEvent.Invoke( currentInvitation );
    }
    
    private void OnAcceptButtonClicked()
    {
        acceptButtonClickedEvent.Invoke( currentInvitation );
    }

    public void SetFamilyInvitation( Invitation invitation )
    {
        currentInvitation = invitation;
        familyNameText.text = invitation.CircleName;
        invitationMessageText.text = string.Format( invitationMessagePattern, invitation.InviterEmail );
    }
}
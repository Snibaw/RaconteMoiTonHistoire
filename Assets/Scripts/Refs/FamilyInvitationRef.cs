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
    [ SerializeField ] private Image backgroundBorderImage;

    public static readonly UnityEvent<Family> denyButtonClickedEvent = new UnityEvent<Family>();
    public static readonly UnityEvent<Family> acceptButtonClickedEvent = new UnityEvent<Family>();

    private Family currentFamily;

    private void Start()
    {
        denyButton.onClick.SetListener( OnDenyButtonClicked, true );
        acceptButton.onClick.SetListener( OnAcceptButtonClicked, true );
    }

    private void OnDenyButtonClicked()
    {
        denyButtonClickedEvent.Invoke( currentFamily );
    }
    
    private void OnAcceptButtonClicked()
    {
        acceptButtonClickedEvent.Invoke( currentFamily );
    }

    public void SetFamily( Family family )
    {
        currentFamily = family;
        familyNameText.text = family.Name;

        int familyIndex = FamilyUtils.GetFamilyIndex( family );
        backgroundBorderImage.color = QuestionUtils.CategoryList[ familyIndex % QuestionUtils.CategoryList.Count ].IconBackgroundColor;
        //TODO : Add familyFaceImage + members + pages écrites
    }
}
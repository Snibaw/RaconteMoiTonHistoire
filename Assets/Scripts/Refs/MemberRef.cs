using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MemberRef : MonoBehaviour
{
    [ SerializeField ] private Image avatarImage;
    [ SerializeField ] private TMP_Text avatarText;
    [ SerializeField ] private TMP_Text nameText;
    [ SerializeField ] private TMP_Text roleText;
    [ SerializeField ] private Button removeMemberButton;
    
    public static readonly UnityEvent<Member> removeMemberRefClickedEvent = new UnityEvent<Member>();

    private Member currentMember;

    private void Start()
    {
        removeMemberButton.onClick.SetListener( OnDeleteMemberRefClicked, true );
    }

    private void OnDeleteMemberRefClicked()
    {
        removeMemberRefClickedEvent.Invoke( currentMember );
    }

    public void SetMember( Member member, bool isPlayerOwner, bool isPlayerCurrentMember )
    {
        currentMember = member;
        
        User user = UserUtils.GetUserLocalInfo( member.id );
        UserUtils.SetUserText(user.GetFullName(), nameText, avatarText);
        avatarImage.sprite = user.Avatar;
        
        roleText.text = isPlayerOwner ? "Chef de famille" : "Membre";
        if(isPlayerCurrentMember) nameText.text += " (Vous)";
    }
}
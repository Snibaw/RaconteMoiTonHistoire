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
    [ SerializeField ] private Button memberButton;
    [ SerializeField ] private Button removeMemberButton;
    
    public static readonly UnityEvent<Member> memberRefClickedEvent = new UnityEvent<Member>();
    public static readonly UnityEvent<Member> removeMemberRefClickedEvent = new UnityEvent<Member>();

    private Member currentMember;

    private void Start()
    {
        memberButton.onClick.SetListener( OnMemberRefClicked, true );
        removeMemberButton.onClick.SetListener( OnDeleteMemberRefClicked, true );
    }

    private void OnMemberRefClicked()
    {
        memberRefClickedEvent.Invoke( currentMember );
    }
    
    private void OnDeleteMemberRefClicked()
    {
        removeMemberRefClickedEvent.Invoke( currentMember );
    }

    public void SetMember( Member member, bool isUserOwner, bool isUserCurrentPlayer )
    {
        currentMember = member;
        
        User user = UserUtils.GetUserLocalInfo( member.id );
        UserUtils.SetUserText(user.GetFullName(), nameText, avatarText);
        avatarImage.sprite = user.Avatar;
        
        roleText.text = isUserOwner && isUserCurrentPlayer ? "Chef de famille" : "Membre";
        if(isUserCurrentPlayer) nameText.text += " (Vous)";
        removeMemberButton.gameObject.SetActive(!isUserCurrentPlayer && isUserOwner);
    }
}
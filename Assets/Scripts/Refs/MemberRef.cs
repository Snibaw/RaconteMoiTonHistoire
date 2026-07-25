using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MemberRef : MonoBehaviour
{
    [ SerializeField ] private TMP_Text memberName;
    [ SerializeField ] private TMP_Text memberRole;
    [ SerializeField ] private Image memberIcon;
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
        memberName.text = member.Firstname + " " + member.Lastname;
        memberRole.text = isPlayerOwner ? "Chef de famille" : "Membre";
        if(isPlayerCurrentMember) memberRole.text += " (Vous)";
        //TODO : Add memberIcon
    }
}
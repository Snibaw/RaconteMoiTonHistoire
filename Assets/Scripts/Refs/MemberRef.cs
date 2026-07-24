using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MemberRef : MonoBehaviour
{
    [ SerializeField ] private Button memberButton;
    [ SerializeField ] private TMP_Text memberName;
    [ SerializeField ] private TMP_Text memberRole;
    [ SerializeField ] private Image memberIcon;
    [ SerializeField ] private Button deleteMemberButton;

    public static readonly UnityEvent<Member> memberRefClickedEvent = new UnityEvent<Member>();
    public static readonly UnityEvent<Member> deleteMemberRefClickedEvent = new UnityEvent<Member>();

    private Member currentMember;

    private void Start()
    {
        memberButton.onClick.SetListener( OnMemberRefClicked, true );
        deleteMemberButton.onClick.SetListener( OnDeleteMemberRefClicked, true );
    }

    private void OnDeleteMemberRefClicked()
    {
        deleteMemberRefClickedEvent.Invoke( currentMember );
    }

    private void OnMemberRefClicked()
    {
        memberRefClickedEvent.Invoke( currentMember );
    }

    public void SetMember( Member member, bool isPlayerOwner, bool isPlayerCurrentMember )
    {
        currentMember = member;
        memberName.text = member.Firstname + " " + member.Lastname;
        memberRole.text = isPlayerOwner ? "Chef de famille" : "Membre";
        if(isPlayerCurrentMember) memberRole.text += " (Vous)";
        memberButton.gameObject.SetActive(isPlayerOwner && !isPlayerCurrentMember);
        //TODO : Add memberIcon
    }
}
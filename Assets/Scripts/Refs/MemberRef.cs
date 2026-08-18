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
        User randomUser = UserUtils.GetRandomUserInfo();
        avatarText.text = randomUser.FirstName.Length > 0 ? randomUser.FirstName[0].ToString().ToUpper() : "X";
        avatarImage.sprite = randomUser.Avatar;
        nameText.text = randomUser.GetPlayerFullName();
        // memberName.text = member.Firstname + " " + member.Lastname;
        roleText.text = isPlayerOwner ? "Chef de famille" : "Membre";
        if(isPlayerCurrentMember) nameText.text += " (Vous)";
    }
}
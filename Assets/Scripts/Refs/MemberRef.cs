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
    
    public static readonly UnityEvent<MemberDto> memberRefClickedEvent = new UnityEvent<MemberDto>();
    public static readonly UnityEvent<MemberDto> removeMemberRefClickedEvent = new UnityEvent<MemberDto>();

    private MemberDto currentMemberDto;

    private void Start()
    {
        memberButton.onClick.SetListener( OnMemberRefClicked, true );
        removeMemberButton.onClick.SetListener( OnDeleteMemberRefClicked, true );
    }

    private void OnMemberRefClicked()
    {
        memberRefClickedEvent.Invoke( currentMemberDto );
    }
    
    private void OnDeleteMemberRefClicked()
    {
        removeMemberRefClickedEvent.Invoke( currentMemberDto );
    }

    public void SetMember( MemberDto memberDto )
    {
        currentMemberDto = memberDto;
        
        User user = UserUtils.GetUserLocalInfo( memberDto.id );
        UserUtils.SetUserText(user.GetFullName(), nameText, avatarText);
        avatarImage.sprite = user.Avatar;

        bool isUserOwner = memberDto.id == FamilyUtils.CurrentFamily.OwnerId;
        bool isUserPlayer = memberDto.id == UserUtils.Player.Id;
        bool isPlayerOwner = UserUtils.Player.Id == FamilyUtils.CurrentFamily.OwnerId;
        
        roleText.text = isUserOwner ? "Chef de famille" : "Membre";
        if(isUserPlayer) nameText.text += " (Vous)";
        removeMemberButton.gameObject.SetActive(isPlayerOwner && !isUserPlayer);
    }
}
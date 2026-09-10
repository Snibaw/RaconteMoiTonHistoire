using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Invitation
{
    public int Id { get; set; } = -1;
    public int CircleId { get; set; } = -1;
    public string CircleName { get; set; } = "Unknown Circle";
    public int InviterId { get; set; } = -1;
    public string InviterEmail { get; set; } = "Unknown Inviter";
    public int InvitedId { get; set; } = -1;
    public string InvitedEmail { get; set; } = "Unknown Invited";
    public string Status { get; set; } = "Unknown Status";
    public string CreatedAt { get; set; } = "Unknown Date";
    
    public Invitation() {}

    public Invitation( InvitationDto invitation_dto )
    {
        Id = invitation_dto.id;
        CircleId = invitation_dto.circleId;
        CircleName = invitation_dto.circleName;
        InviterId = invitation_dto.inviterId;
        InviterEmail = invitation_dto.inviterEmail;
        InvitedId = invitation_dto.invitedId;
        InvitedEmail = invitation_dto.invitedEmail;
        Status = invitation_dto.status;
        CreatedAt = invitation_dto.createdAt;
    }
}

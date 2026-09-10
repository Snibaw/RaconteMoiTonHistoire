using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

[ Serializable ]
public class InvitationDto
{
    public int id;
    public int circleId;
    public string circleName;
    public int inviterId;
    public string inviterEmail;
    public int invitedId;
    public string invitedEmail;
    public string status;
    public string createdAt;
}
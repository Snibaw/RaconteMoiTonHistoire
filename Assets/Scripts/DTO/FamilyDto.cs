using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

[ Serializable ]
public class FamilyDto
{
    public int id;
    public string name;
    public int ownerId;
    public string createdAt;
    public List<MemberDto> members;
}
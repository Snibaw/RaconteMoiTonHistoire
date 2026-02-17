using System;
using System.Collections.Generic;
using UnityEngine.Serialization;

[ Serializable ]
public class FamilyDto
{
    public int id;
    public string name;
    public string ownerId;
    public List<Member> members;
}
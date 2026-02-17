using System;
using System.Collections.Generic;
using UnityEngine;

public class Family
{
    public int Id { get; set; } = -1;
    public string Name { get; set; } = "Unknown Family";
    public int OwnerId { get; set; } = -1;
    public List<Member> Members { get; set; } = new List<Member>();
    
    // Not DTO
    public int NumberOfMembers { get; set; } = 0;
    public string NameOfMembers { get; set; } = "Unknown Members";
    public bool IsSynced { get; set; } = true;
    
    public Family() {}

    public Family( FamilyDto family_dto )
    {
        Id = family_dto.id;
        Name = family_dto.name;
        OwnerId = int.Parse( family_dto.ownerId );
        Members = family_dto.members;
    }
    
    public Family(FamilySave family_save)
    {
        Id = family_save.data.id;
        Name = family_save.data.name;
        OwnerId = int.Parse( family_save.data.ownerId );
        Members = family_save.data.members;
        IsSynced = family_save.needSync;
    }
}

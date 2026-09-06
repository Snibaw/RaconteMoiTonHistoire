using System;
using System.Collections.Generic;
using System.Linq;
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
        OwnerId = family_dto.ownerId;
        Members = family_dto.members;
    }
    
    public Family(FamilySave family_save)
    {
        Id = family_save.data.id;
        Name = family_save.data.name;
        OwnerId = family_save.data.ownerId;
        Members = family_save.data.members;
        IsSynced = family_save.needSync;
    }

    public int NumberOfAnswersInFamily()
    {
        List<int> membersIds = Members.Select(member => member.id).ToList();
        return QuestionUtils.Answers.Values.Count(answer => membersIds.Contains(answer.UserId));
    }
}

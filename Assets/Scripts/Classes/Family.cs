using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Family
{
    public int Id { get; set; } = -1;
    public string Name { get; set; } = "Unknown Family";
    public int OwnerId { get; set; } = -1;
    public string CreatedAt { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    public List<MemberDto> Members { get; set; } = new List<MemberDto>();
    
    // Not DTO
    public int NumberOfMembers { get; set; } = 0;
    public string NameOfMembers { get; set; } = "Unknown Members";
    
    public Family() {}

    public Family( FamilyDto family_dto )
    {
        Id = family_dto.id;
        Name = family_dto.name;
        OwnerId = family_dto.ownerId;
        Members = family_dto.members;
    }

    public int NumberOfAnswersInFamily()
    {
        List<int> membersIds = Members.Select(member => member.id).ToList();
        return QuestionUtils.Answers.Values.Count(answer => membersIds.Contains(answer.UserId));
    }
}

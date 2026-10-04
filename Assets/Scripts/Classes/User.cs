using System;
using System.Collections.Generic;
using UnityEngine;

public class User
{
    public int Id { get; set; } = -1;
    public string Email { get; set; } = "Unknown Email";
    public string FirstName { get; set; } = "Unknown FirstName";
    public string LastName { get; set; } = "Unknown LastName";
    public string CreatedAt { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    public int CirclesCount { get; set; } = 0;
    public Sprite Avatar { get; set; } = null;
    
    public User() {}

    public User( UserDto user_dto )
    {
        Id = user_dto.id;
        Email = user_dto.email;
        FirstName = user_dto.firstname;
        LastName = user_dto.lastname;
        CreatedAt = user_dto.createdAt;
        CirclesCount = user_dto.circlesCount;
        Avatar = UserUtils.GetUserAvatar(Id);
    }
    
    public User( UserResponse user_response )
    {
        Id = user_response.id;
        Email = user_response.email;
        FirstName = user_response.firstname;
        LastName = user_response.lastname;
        CreatedAt = user_response.createdAt;
        CirclesCount = user_response.circlesCount;
        Avatar = UserUtils.GetUserAvatar(Id);
    }
    
    public UserDto ToDto()
    {
        return new UserDto()
        {
            id = Id,
            email = Email,
            firstname = FirstName,
            lastname = LastName,
        };
    }

    public string GetFullName()
    {
        return $"{FirstName} {LastName}";
    }
}

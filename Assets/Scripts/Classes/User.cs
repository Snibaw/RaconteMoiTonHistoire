using System;
using System.Collections.Generic;
using UnityEngine;

public class User
{
    public int Id { get; set; } = -1;
    public string Email { get; set; } = "Unknown Email";
    public string FirstName { get; set; } = "Unknown FirstName";
    public string LastName { get; set; } = "Unknown LastName";
    public Sprite Avatar { get; set; } = null;
    
    public User() {}

    public User( UserDto user_dto )
    {
        Id = user_dto.id;
        Email = user_dto.email;
        FirstName = user_dto.firstname;
        LastName = user_dto.lastname;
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

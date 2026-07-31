using System;
using System.Collections.Generic;
using UnityEngine;

public class User
{
    public int Id { get; set; } = -1;
    public string Email { get; set; } = "Unknown Email";
    public string FirstName { get; set; } = "Unknown FirstName";
    public string LastName { get; set; } = "Unknown LastName";
    public string Password { get; set; } = "Unknown Password";
    public Sprite Avatar { get; set; } = null;
    public bool IsSynced { get; set; } = true;
    
    public User() {}

    public User( UserDto user_dto )
    {
        Id = user_dto.id;
        Email = user_dto.email;
        FirstName = user_dto.firstname;
        LastName = user_dto.lastname;
        Password = user_dto.password;
    }
    
    public User(UserSave user_save)
    {
        Id = user_save.data.id;
        Email = user_save.data.email;
        FirstName = user_save.data.firstname;
        LastName = user_save.data.lastname;
        Password = user_save.data.password;
    }
    
    public UserDto ToDto()
    {
        return new UserDto()
        {
            id = Id,
            email = Email,
            firstname = FirstName,
            lastname = LastName,
            password = Password
        };
    }

    public string GetPlayerFullName()
    {
        return $"{FirstName} {LastName}";
    }
}

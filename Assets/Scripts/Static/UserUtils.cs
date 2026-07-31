using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public static class UserUtils
{
    private static List<string> randomFirstName = new List<string> { "Alice", "Bob", "Charlie", "Diana", "Ethan", "Fiona", "George", "Hannah", "Ian", "Julia" };
    private static List<string> randomLastName = new List<string> { "Smith", "Johnson", "Williams", "Brown", "Jones", "Miller", "Davis", "Garcia", "Rodriguez", "Wilson" };
    
    public static User Player { get; private set; }
    
    public async static Task FetchPlayer()
    {
#if UNITY_EDITOR
        int forcedID = ReferenceManager.Instance.ReferenceSo.DebugSo.PlayerId;
        if( forcedID >= 0)
        {
            Player = await ApiUtils.GetUserInfo( forcedID );
            return;
        }
#endif
        int userId = PlayerPrefs.GetInt("userId", -1);
        
        if( userId == -1)
        {
            Player = await ApiUtils.CreateTestUser();
            PlayerPrefs.SetInt("userId", Player.Id);
            PlayerPrefs.Save();
        }
        else
        {
            Player = await ApiUtils.GetUserInfo( userId );
        }
    }

    public static User GetRandomUserInfo()
    {
        string firstName = randomFirstName[ Random.Range( 0, randomFirstName.Count ) ];
        string lastName = randomLastName[ Random.Range( 0, randomLastName.Count ) ];
        string email = $"{firstName.ToLower()}.{lastName.ToLower()}@example.com";
        string password = "RandomPassword" + Random.Range( 1, 1000 );
        Sprite avatar = ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites[Random.Range(0, ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites.Count)];

        return new User()
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Password = password,
            Avatar = avatar
        };
    }
}

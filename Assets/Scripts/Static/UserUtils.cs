using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public static class UserUtils
{
    private static Dictionary<int, User> userKnownDictionary = new Dictionary<int, User>();
    public static Dictionary<int, User> UserKnownDictionary => userKnownDictionary;
    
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


    public static User GetUserLocalInfo(int id)
    {
        if (userKnownDictionary.TryGetValue(id, out User user) && user != null)
        {
            return user;
        }

        Debug.LogWarning($"User with ID {id} not found in known users.");
        return new User() { Id = id, FirstName = "Unknown", LastName = "User", Email = "", Avatar = ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites[ id % ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites.Count ] };
    }

    public static void SetPlayerText( TMP_Text nameText, TMP_Text avatarText ) => SetUserText(Player.GetFullName(), nameText, avatarText);

    public static void SetUserText( string fullName, TMP_Text nameText, TMP_Text avatarText )
    {
        if( string.IsNullOrEmpty( fullName ) )
        {
            avatarText.text = "U";
            nameText.text = "Utilisateur";
        }
        else
        {
            avatarText.text = fullName[0].ToString().ToUpper();
            nameText.text = fullName;
        }
    }

    public static void RefreshUserKnow()
    {
        userKnownDictionary.Clear();
        foreach (Family family in FamilyUtils.Families)
        {
            foreach (Member member in family.Members)
            {
                User user = new User()
                {
                    Id = member.id,
                    FirstName = member.firstname,
                    LastName = member.lastname,
                    Email = member.email,
                    Avatar = ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites[ member.id % ReferenceManager.Instance.ReferenceSo.DebugSo.PossibleAvatarSprites.Count ]
                };
                
                userKnownDictionary[user.Id] = user;
            }
        }
    }
}

using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public static class PlayerUtils
{
    public static int TotalAnsweredQuestions { get; set; } = 0;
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
}

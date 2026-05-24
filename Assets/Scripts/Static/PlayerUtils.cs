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
        UserSave userSave = CacheUtils.LocalSaveData.user;
        
        if( userSave?.data == null)
        {
            Player = await ApiUtils.CreateTestUser();
        }
        else
        {
            Player = await ApiUtils.GetUserInfo( userSave.data.id );
        }
        
        CacheUtils.LocalSaveData.user = new UserSave() 
        {
            data = Player.ToDto(), needSync = false
        };
        CacheUtils.Save();
    }
}

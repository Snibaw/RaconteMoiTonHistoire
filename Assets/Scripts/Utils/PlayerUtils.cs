using UnityEngine;

public static class PlayerUtils
{
    private static string playerName;

    public static string PlayerName
    {
        get
        {
            //TODO : Find player from save data$
            if( string.IsNullOrEmpty( playerName ) )
            {
                playerName = System.Environment.UserName;
            }

            return playerName;
        }
    }
}

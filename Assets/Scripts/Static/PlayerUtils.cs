using UnityEngine;

public static class PlayerUtils
{
    public static int TotalAnsweredQuestions { get; set; } = 0;
    
    private static string playerName;
    private static int playerId = -1;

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
    
    public static int PlayerId
    {
        get
        {
            //TODO : Find player
            return playerId;
        }
    }
}

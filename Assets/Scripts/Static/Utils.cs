using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class Utils
{
    private static readonly string[] dozens = { "", "X", "XX", "XXX", "XL", "L", "LX", "LXX", "LXXX", "XC" };
    private static readonly string[] units = { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };
    
    public static void SetListener( this UnityEvent unity_event, UnityAction action, bool toggle )
    {
        unity_event.RemoveListener( action );

        if( toggle )
            unity_event.AddListener( action );
    }

    public static void SetListener<T>( this UnityEvent<T> unity_event, UnityAction<T> action, bool toggle )
    {
        unity_event.RemoveListener( action );

        if( toggle )
            unity_event.AddListener( action );
    }

    public static void SetListener<T1, T2>(this UnityEvent<T1, T2> unity_event, UnityAction<T1, T2> action, bool toggle)
    {
        unity_event.RemoveListener(action);

        if (toggle)
            unity_event.AddListener(action);
    }
    
    public static void DebugLogMessage( string message )
    {
        Debug.Log( message );
    }

    public static Sprite Base64ToSprite( string base64 )
    {
        if( string.IsNullOrEmpty( base64 ) )
            return null;

        try
        {
            string b = base64.Trim();

            // 1) If it contains the data:image prefix, remove everything up to the comma
            int prefixIndex = b.IndexOf( "data:image", StringComparison.OrdinalIgnoreCase );

            if( prefixIndex >= 0 )
            {
                int commaIndex = b.IndexOf( ',', prefixIndex );

                if( commaIndex >= 0 && commaIndex + 1 < b.Length )
                    b = b.Substring( commaIndex + 1 ).Trim();
                else
                {
                    Debug.LogError( "Base64ToSprite: found data:image but no comma separator." );
                    return null;
                }
            }

            byte[] imageBytes = Convert.FromBase64String( b );
            
            Texture2D texture = new Texture2D( 2, 2 );

            if( !texture.LoadImage( imageBytes ) )
            {
                Debug.LogError( "Base64ToSprite: LoadImage failed — data may not be a valid image." );
                return null;
            }

            return Sprite.Create(
                texture,
                new Rect( 0, 0, texture.width, texture.height ),
                new Vector2( 0.5f, 0.5f )
            );
        }
        catch( Exception e )
        {
            Debug.LogError( "Base64ToSprite: unexpected error -> " + e.Message );
            return null;
        }
    }
    


    public static Color HexToColor(string hex)
    {
        if (!hex.StartsWith("#"))
            hex = "#" + hex;

        if (ColorUtility.TryParseHtmlString(hex, out Color color))
            return color;

        return Color.white;
    }
    
    public static DateTime ParseDateTime(string date_time_string)
    {
        return DateTime.TryParse(date_time_string, out DateTime result) ? result : DateTime.MinValue;
    }
    
    public static string GetRomanNumber(int number)
    {
        return dozens[(number % 100) / 10] +
            units[number % 10];
    }
    
    public static string FormatDateToReadableString(string dateTimeString)
    {
        if (DateTime.TryParse(dateTimeString, out DateTime dateTime))
        {
            return dateTime.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("fr-FR"));
        }

        return "Date invalide";
    }

    public async static void RebuildLayout( RectTransform container )
    {
        for(int i = 0; i < 3; i++)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(container);
            await Task.Yield();
        }
    }

    public static int GetDaysSinceDate( string dateTimeString )
    {
        if (DateTime.TryParse(dateTimeString, out DateTime dateTime))
        {
            TimeSpan timeSpan = DateTime.UtcNow - dateTime.ToUniversalTime();
            return (int)timeSpan.TotalDays;
        }

        return 999;
    }
}
using System;
using UnityEngine;
using UnityEngine.Events;

public static class Utils
{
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
    
    public static Sprite Base64ToSprite(string base64)
    {
        if (string.IsNullOrEmpty(base64))
            return null;

        try
        {
            // 🔹 Étape 1 : essayer de décoder une fois
            string decoded;
            try
            {
                decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(base64));
            }
            catch
            {
                decoded = null;
            }

            // 🔹 Étape 2 : si le texte décodé contient "data:image"
            if (!string.IsNullOrEmpty(decoded) && decoded.StartsWith("data:image"))
            {
                int commaIndex = decoded.IndexOf(',');
                if (commaIndex >= 0)
                {
                    base64 = decoded.Substring(commaIndex + 1); // on garde juste la vraie image base64
                }
            }

            // 🔹 Étape 3 : décodage final de l’image
            byte[] imageBytes = Convert.FromBase64String(base64);

            Texture2D texture = new Texture2D(2, 2);
            if (!texture.LoadImage(imageBytes))
            {
                Debug.LogError("Erreur : les données Base64 ne sont pas une image valide.");
                return null;
            }

            return Sprite.Create(
                texture,
                new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f)
            );
        }
        catch (Exception e)
        {
            Debug.LogError("Erreur conversion Base64 → Sprite : " + e.Message);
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
}
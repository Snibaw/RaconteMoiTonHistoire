using System;
using System.Collections.Generic;
using System.IO;
using Unity.Notifications.Android;
using UnityEngine;
using UnityEngine.Android;

public static class NotificationUtils
{
    private const string NotificationsKey = "NotificationsEnabled";
    private const string ChannelId = "daily_question_channel";
    
    private static readonly List<(string title, string text)> dailyMessages = new()
    {
        (
            "💭 Question du jour",
            "Une nouvelle question vous attend. Venez partager votre histoire !"
        ),
        (
            "📖 Un souvenir à raconter",
            "Prenez 2 minutes pour partager un moment de votre vie."
        ),
        (
            "❤️ Votre histoire compte",
            "Un nouveau souvenir peut rapprocher votre famille."
        ),
        (
            "👨‍👩‍👧 Un moment en famille",
            "Quelle histoire allez-vous transmettre aujourd'hui ?"
        ),
        (
            "✍️ À vos souvenirs",
            "Une question vous attend pour écrire un nouveau chapitre."
        ),
        (
            "🌅 Petit moment pour vous",
            "Racontez un souvenir qui vous a marqué."
        )
    };
    
    public static bool AreNotificationsEnabled()
    {
        return PlayerPrefs.GetInt(NotificationsKey, 1) == 1;
    }

    public static void ToggleNotifications() => SetNotificationsEnabled( !AreNotificationsEnabled() );
    
    public static void SetNotificationsEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(NotificationsKey, enabled ? 1 : 0);
        PlayerPrefs.Save();

#if UNITY_ANDROID
        if (!enabled)
        {
            AndroidNotificationCenter.CancelAllNotifications();
            AndroidNotificationCenter.CancelAllDisplayedNotifications();
        }
        else
        {
            RequestNotificationPermission();
            ScheduleDailyQuestionNotification();
        }
#endif
    }

    public static void ScheduleDailyQuestionNotification()
    {
#if UNITY_ANDROID

        var channel = new AndroidNotificationChannel()
        {
            Id = ChannelId,
            Name = "Question du jour",
            Description = "Rappels quotidiens pour répondre aux questions",
            Importance = Importance.Default
        };

        AndroidNotificationCenter.RegisterNotificationChannel(channel);


        DateTime now = DateTime.Now;

        DateTime nextNotification = new DateTime(
            now.Year,
            now.Month,
            now.Day,
            19,
            0,
            0
        );

        if (nextNotification <= now)
        {
            nextNotification = nextNotification.AddDays(1);
        }


        var message = GetRandomDailyMessage();


        AndroidNotification notification = new()
        {
            Title = message.title,
            Text = message.text,
            FireTime = nextNotification,
            RepeatInterval = TimeSpan.FromDays(1)
        };


        AndroidNotificationCenter.SendNotification(
            notification,
            ChannelId
        );

#endif
    }
    
    private static (string title, string text) GetRandomDailyMessage()
    {
        int index = UnityEngine.Random.Range(
            0,
            dailyMessages.Count
        );

        return dailyMessages[index];
    }
    
    public static void RequestNotificationPermission()
    {
#if UNITY_ANDROID
        // Android 13+ uniquement (API 33)
        if (GetAndroidVersion() >= 33)
        {
            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
        }
#endif
    }

#if UNITY_ANDROID
    private static int GetAndroidVersion()
    {
        using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
        {
            try
            {
                return version.GetStatic<int>("SDK_INT");
            }
            catch( Exception e )
            {
                Debug.LogError($"Failed to get Android version: {e.Message}");
                return 33;
            }
        }
    }
#endif
}
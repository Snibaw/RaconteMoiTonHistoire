using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class NotificationPopUp : MonoBehaviour
{
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private GameObject checkIcon;
    [SerializeField] private GameObject errorIcon;

    public static NotificationPopUp Instance { get; private set; }

    private Queue<(string message, bool isSuccess)> notificationQueue = new Queue<(string, bool)>();
    private bool isDisplayingNotification = false;

    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    public void EnqueueNotification(string message, bool isSuccess)
    {
        notificationQueue.Enqueue((message, isSuccess));
        if (!isDisplayingNotification)
        {
            DisplayNextNotification();
        }
    }

    private async void DisplayNextNotification()
    {
        if (notificationQueue.Count == 0)
        {
            isDisplayingNotification = false;
            return;
        }

        isDisplayingNotification = true;
        (string message, bool isSuccess) = notificationQueue.Dequeue();

        notificationText.text = message;
        checkIcon.SetActive(isSuccess);
        errorIcon.SetActive(!isSuccess);

        gameObject.SetActive(true);
        await Task.Delay(3000);
        gameObject.SetActive(false);

        DisplayNextNotification();
    }
}
using System;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TimerText : MonoBehaviour
{
    [SerializeField] private int targetHours = 0;
    [SerializeField] private int targetMinutes = 0;
    [SerializeField] private int targetSeconds = 0;
    
    private TextMeshProUGUI _textMeshPro;
    private DateTime _targetTime;
    
    void Start()
    {
        _textMeshPro = GetComponent<TextMeshProUGUI>();
        DateTime now = DateTime.Now;
        _targetTime = new DateTime(
            now.Year, 
            now.Month, 
            now.Day, 
            targetHours, 
            targetMinutes, 
            targetSeconds
        );
        
        if(_targetTime < now)
        {
            _targetTime = _targetTime.AddDays(1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        TimeSpan timeRemaining = _targetTime - DateTime.Now;
        
        if (timeRemaining.TotalSeconds <= 0)
        {
            _textMeshPro.text = "00:00:00";
            return;
        }
        
        int hours = Mathf.FloorToInt((float)timeRemaining.TotalHours);
        int minutes = timeRemaining.Minutes;
        int seconds = timeRemaining.Seconds;

        _textMeshPro.text = $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}

using System;
using UnityEngine;

[Serializable]
public class TimeDisplay
{
    [SerializeField] private bool hours;
    [SerializeField] private bool minutes;
    [SerializeField] private bool seconds;
    [SerializeField] private bool milliseconds;
    
    public string GetTime(float time)
    {
        var timeSpan = TimeSpan.FromSeconds(time);
        var timeString = "";
        
        if (hours)
        {
            timeString = timeSpan.Hours.ToString("00");    
        }

        if (minutes)
        {
            if (hours)
            {
                timeString += ":";
            }
            
            timeString += timeSpan.Minutes.ToString("00");
        }

        if (seconds)
        {
            if (minutes)
            {
                timeString += ":";
            }
            
            timeString += timeSpan.Seconds.ToString("00");
        }

        if (!milliseconds)
            return timeString;
        
        if (seconds)
        {
            timeString += ".";
        }
        
        var milli = timeSpan.Milliseconds.ToString("00");
        if (milli.Length > 2)
        {
            milli = milli.Substring(0, 2);
        }
        
        timeString += milli;

        return timeString;
    }
}

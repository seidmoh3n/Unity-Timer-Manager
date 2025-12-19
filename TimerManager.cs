using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance { get; private set; }

    private class TimerData
    {
        public string Key;
        public DateTime EndTime;
        public int ElementCount;
        public Action<string> OnUpdate;
        public Action OnEnd;
    }

    private readonly Dictionary<string, TimerData> activeTimers = new Dictionary<string, TimerData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartTimer(string timerKey, DateTime endTime, int elementCount, Action<string> updateDisplayAction, Action endAction)
    {
        activeTimers[timerKey] = new TimerData
        {
            Key = timerKey,
            EndTime = endTime,
            ElementCount = elementCount,
            OnUpdate = updateDisplayAction,
            OnEnd = endAction
        };
    }

    public void StartTimer(string timerKey, DateTime endTime, int elementCount, Action endAction)
    {
        activeTimers[timerKey] = new TimerData
        {
            Key = timerKey,
            EndTime = endTime,
            ElementCount = elementCount,
            OnEnd = endAction
        };
    }

    public void StopTimer(string timerKey)
    {
        if (activeTimers.ContainsKey(timerKey))
        {
            activeTimers.Remove(timerKey);
        }
    }

    private void Update()
    {
        if (activeTimers.Count == 0) return;

        var now = DateTime.UtcNow;

        foreach (var kvp in activeTimers.Values.ToList())
        {
            var remaining = kvp.EndTime - now;
            if (remaining.TotalSeconds > 0)
            {
                kvp.OnUpdate?.Invoke(FormatTime(remaining, kvp.ElementCount));
            }
            else
            {
                activeTimers.Remove(kvp.Key);
                kvp.OnUpdate?.Invoke(FormatTime(TimeSpan.Zero, kvp.ElementCount));
                kvp.OnEnd?.Invoke();
            }
        }
    }

    public string FormatTime(TimeSpan timeLeft, int elementCount)
    {
        var parts = new List<string>();
        if (timeLeft.Days > 0) parts.Add($"{timeLeft.Days} روز");
        if (timeLeft.Hours > 0) parts.Add($"{timeLeft.Hours} ساعت");
        if (timeLeft.Minutes > 0) parts.Add($"{timeLeft.Minutes} دقیقه");
        if (timeLeft.Seconds > 0) parts.Add($"{timeLeft.Seconds} ثانیه");

        if (parts.Count == 0) return "0 ثانیه";

        return string.Join(" ", parts.Take(elementCount));
    }
}

# Unity Timer Manager 

A centralized and reusable timer system for Unity projects.

## Features
- Multiple concurrent timers
- Key-based timer management
- UI update callbacks
- End timer callbacks
- Scene persistent (Singleton)
- Uses UTC time for consistency

## Usage (very simple)

```csharp
TimerManager.Instance.StartTimer(
    "EventTimer",
    DateTime.UtcNow.AddMinutes(10),
    2,
    time => timerText.text = time,
    () => Debug.Log("Timer ended")
);

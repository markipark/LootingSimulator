using System;

public class TimerSystem
{
    public float TimeRemaining { get; private set; }
    public float StartTime { get; private set; }

    public bool IsRunning { get; private set; }

    public event Action<float> OnTimeUpdated;
    public event Action OnTimerFinished;

    public TimerSystem(float startTime)
    {
        StartTime = startTime;
        TimeRemaining = startTime;
        IsRunning = true;
    }

    public void Tick(float deltaTime)
    {
        if (!IsRunning) return;

        TimeRemaining -= deltaTime;
        OnTimeUpdated?.Invoke(TimeRemaining);

        if (TimeRemaining <= 0)
        {
            TimeRemaining = 0;
            IsRunning = false;
            OnTimerFinished?.Invoke();
        }
    }

    public void Reset()
    {
        TimeRemaining = StartTime;
        IsRunning = true;
        OnTimeUpdated?.Invoke(TimeRemaining);
    }

    public void ForceFinish()
    {
        TimeRemaining = 0;
        IsRunning = false;
        OnTimerFinished?.Invoke();
    }
}
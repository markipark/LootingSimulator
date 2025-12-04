using System;

public class ScoreSystem
{
    public int Score { get; private set; }

    public event Action<int> OnScoreChanged;

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }
}
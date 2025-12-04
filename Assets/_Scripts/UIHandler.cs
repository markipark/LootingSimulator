using TMPro;
using UnityEngine;

public class UIHandler : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    private void Start()
    {
        // Score System events
        GameManager.Instance.ScoreSystem.OnScoreChanged += UpdateScoreUI;
        UpdateScoreUI(GameManager.Instance.ScoreSystem.Score);

        // Timer System events
        GameManager.Instance.TimerSystem.OnTimeUpdated += UpdateTimerUI;
        GameManager.Instance.TimerSystem.OnTimerFinished += OnTimerFinished;
        UpdateTimerUI(GameManager.Instance.TimerSystem.TimeRemaining);
    }

    private void UpdateScoreUI(int score)
    {
        scoreText.text = "Score: " + score;
    }

    private void UpdateTimerUI(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void OnTimerFinished()
    {
        timerText.text = "00:00";
        Debug.Log("TIMES UP! GAME OVER!");
    }
}

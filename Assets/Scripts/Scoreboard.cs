using UnityEngine;

public class Scoreboard : MonoBehaviour
{
  [SerializeField] private int score = 0;
  [SerializeField] private TextUpdater textUpdater;

  public delegate void OnScoreThresholdReached();
  public event OnScoreThresholdReached ScoreThresholdReached;

  void Awake()
  {
    Debug.Log("Initial Scoreboard.cs init score " + score);
    textUpdater = FindFirstObjectByType<TextUpdater>();
  }

  public void IncreaseScore(int amount)
  {
    score += amount;
    Debug.Log("Score " + score);
    textUpdater.UpdateText(score);

    if (score % 100 == 0)
    {
      Debug.Log("SCoreboard.cs - Score threshold reached!");
      ScoreThresholdReached?.Invoke();
    }
  }
}
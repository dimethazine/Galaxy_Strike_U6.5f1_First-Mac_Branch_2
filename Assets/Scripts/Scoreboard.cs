using UnityEngine;

public class Scoreboard : MonoBehaviour
{
  [SerializeField] private int score = 0;
  [SerializeField] private TextUpdater textUpdater;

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
  }
}
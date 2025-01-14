using UnityEngine;

public class HealthManager
{
  private int hitPoints;
  private int score;
  private GameObject destroyedVFX;
  private GameObject owner;
  private Scoreboard scoreboard;


  public HealthManager(int initialHitPoints, GameObject destroyedEffect, GameObject ownerObject, Scoreboard scoreboardRef, int scoreValue)
  {
    hitPoints = initialHitPoints;
    destroyedVFX = destroyedEffect;
    owner = ownerObject;
    scoreboard = scoreboardRef;
    score = scoreValue;
  }

  public void ProcessHit()
  {
    hitPoints--;
    if (hitPoints <= 0)
    {
      if (destroyedVFX != null)
      {
        Object.Instantiate(destroyedVFX, owner.transform.position, Quaternion.identity);
      }
      Object.Destroy(owner);

      if (scoreboard != null)
      {
        scoreboard.IncreaseScore(score);
      }
      else
      {
        Debug.LogWarning("Scoreboard is not assigned!");
      }
    }
  }
}
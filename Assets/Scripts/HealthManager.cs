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

  public void ProcessHit(int damage)
  {
    Debug.Log($"HealthManager: Processing {damage} damage. Remaining HP before hit: {hitPoints}");

    hitPoints -= damage;
    if (hitPoints <= 0)
    {
      Debug.Log($"HealthManager: {owner.name} destroyed!");

      int experienceGained = score * 10;

      PlayerLeveling playerLeveling = UnityEngine.Object.FindFirstObjectByType<PlayerLeveling>();

      if (playerLeveling != null)
      {
        playerLeveling.AddExperience(experienceGained);
        Debug.Log($"Player gained {experienceGained} XP.");
      }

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
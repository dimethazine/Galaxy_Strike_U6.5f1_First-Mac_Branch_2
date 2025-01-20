using UnityEngine;

public class PlayerLeveling : MonoBehaviour
{
  private int level = 1;
  private int experience = 0;
  BuffManager buffManager;

  public void Start()
  {
    buffManager = GetComponent<BuffManager>();
  }

  public void AddExperience(int amount)
  {
    experience += amount;
    CheckLevelUp();
  }

  private void CheckLevelUp()
  {
    int experienceToNextLevel = 1000 * level;
    if (experience >= experienceToNextLevel)
    {
      level++;
      Debug.Log($"PlayerLeveling.cs - You have leveled up to level {level}!");
      // OnLevelUp();

      buffManager.IncreaseDamageMultiplier(0.5f);
      buffManager.IncreaseFireRateMultiplier(0.05f);
    }
  }

  // public void OnLevelUp()
  // {
  //   var playerWeapon = GetComponent<PlayerWeapon>();
  //   if (playerWeapon != null)
  //   {
  //     playerWeapon.IncreaseFireRate();
  //   }
  // }

  // public int GetLevel()
  // {
  //   return level;
  // }

  // public int GetCurrentDamage()
  // {
  //   return baseDamage + (damageIncreasePerLevel * (level - 1));
  // }
}
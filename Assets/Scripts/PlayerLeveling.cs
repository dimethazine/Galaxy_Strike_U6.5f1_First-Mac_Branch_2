using UnityEngine;

public class PlayerLeveling : MonoBehaviour
{
  private int level = 1;
  private int experience = 0;
  private int damageIncreasePerLevel = 5;
  private int baseDamage = 10;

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
      Debug.Log($"PlayerLeveling.cs - You have leveled up to level {level}! You now do {GetCurrentDamage()} damage!");
      OnLevelUp();
    }
  }

  public void OnLevelUp()
  {
    var playerWeapon = GetComponent<PlayerWeapon>();
    if (playerWeapon != null)
    {
      playerWeapon.UpdateFireRate();
    }
  }

  public int GetLevel()
  {
    return level;
  }

  public int GetCurrentDamage()
  {
    return baseDamage + (damageIncreasePerLevel * (level - 1));
  }
}
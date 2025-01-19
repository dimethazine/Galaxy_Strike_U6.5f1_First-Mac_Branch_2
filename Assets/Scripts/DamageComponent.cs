using UnityEngine;

public class DamageComponent : MonoBehaviour
{
  private int currentDamage = 10;

  public void SetDamage(int damage)
  {
    currentDamage = damage;
  }

  public int GetDamage()
  {
    return currentDamage;
  }

  public void ApplyDamage(GameObject target)
  {
    Debug.Log($"DamageComponent.cs - Applying {currentDamage} damage to {target.name}");
    var health = target.GetComponent<Enemy>();
    if (health != null)
    {
      health.TakeDamage(currentDamage);
    }
    else
    {
      Debug.LogWarning($"Damagecomponent.cs - Enemy component not found on {target.name}");
    }
  }
}
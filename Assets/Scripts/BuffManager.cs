using System;
using System.Collections;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
  // private float baseDamage = 10f;
  // private float damageMultiplier = 1f;
  // private float fireRate = 0.5f;
  // private float fireRateMultiplier = 1f;
  // public float CurrentDamage => baseDamage * damageMultiplier;
  // public float CurrentFireRate => Math.Max(0.1f, fireRate / fireRateMultiplier);
  public float CurrentDamage { get; private set; } = 10f;
  public float CurrentFireRate { get; private set; } = 1f;
  [SerializeField] GameObject laserPrefab; // prefab for new laser emitter
  [SerializeField] Transform laserParent; // Parent object to keep heirarchy for lasers
  private PlayerWeapon playerWeapon;

  private void Start()
  {
    playerWeapon = GetComponent<PlayerWeapon>();
    if (playerWeapon == null)
    {
      Debug.LogError("BuffManager.cs - PlayerWeapon component is missing!");
    }
  }

  public void IncreaseDamageMultiplier(float multiplier)
  {
    CurrentDamage += CurrentDamage * multiplier;
    // Debug.Log();
  }

  public void IncreaseFireRateMultiplier(float multiplier)
  {
    CurrentFireRate -= CurrentFireRate * multiplier; // 1f is base for fire rate; multiplier 2 = 1 * 2 = 2
    CurrentFireRate = Mathf.Max(CurrentFireRate, 0.1f); // If fire rate is lower than 0.1, set it to 0.1 as the maximum/minimum fire rate
    // playerWeapon.UpdateFireRate(); // TODO
    Debug.Log($"BuffManager.cs - Fire rate increased. Current rate: {CurrentFireRate}");

  }

  public void AddTemporaryLaser(float duration)
  {
    StartCoroutine(SpawnTemporaryLaser(duration));
  }

  public void SetTemporaryFireRateBuff(float amount, float duration)
  {
    StartCoroutine(TemporaryFireRateBuff(amount, duration));
  }

  private IEnumerator SpawnTemporaryLaser(float duration)
  {
    if (playerWeapon == null)
    {
      Debug.LogError("BuffManager.cs - PlayerWeapon not found, cannot add laser.");
      yield break;
    }

    // Spawn a new laser emitter
    GameObject newLaser = Instantiate(laserPrefab, playerWeapon.transform.position, Quaternion.identity, laserParent); // needs to be adjusted //TODO
    playerWeapon.AddLaser(newLaser);

    yield return new WaitForSeconds(duration);

    playerWeapon.RemoveLaser(newLaser);
    Destroy(newLaser);
    Debug.Log($"BuffManager.cs - Temporary laser removed: {newLaser.name}");
  }

  private System.Collections.IEnumerator TemporaryFireRateBuff(float amount, float duration)
  {
    CurrentFireRate += amount;
    yield return new WaitForSeconds(duration);
    CurrentFireRate -= amount;
  }
}
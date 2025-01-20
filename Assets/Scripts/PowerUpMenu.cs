using UnityEngine;

public class PowerUpMenu : MonoBehaviour
{
  [SerializeField] GameObject popupPanel;
  private BuffManager buffManager;

  private void Start()
  {
    buffManager = FindFirstObjectByType<BuffManager>();
    HidePopup();

    var scoreboard = FindFirstObjectByType<Scoreboard>();
    if (scoreboard != null)
    {
      scoreboard.ScoreThresholdReached += ShowPopup;
    }
  }

  public void ShowPopup()
  {
    popupPanel.SetActive(true);
    Time.timeScale = 0f; // Pause the game while choosing a power-up
  }

  public void HidePopup()
  {
    popupPanel.SetActive(false);
    Time.timeScale = 1f; // Resume the game
  }

  public void AddTemporaryLaser()
  {
    if (buffManager != null)
    {
      buffManager.AddTemporaryLaser(10f);
      Debug.Log("PowerUpMenu.cs - Temporary laser added.");
    }
    else
    {
      Debug.LogError("PowerUpMenu.cs - BuffManager not found!");
    }
    HidePopup();
  }

  public void IncreaseDamage()
  {
    buffManager.IncreaseDamageMultiplier(0.05f);
    Debug.LogError("Increase Damage clicked");
    HidePopup();
  }

  public void IncreaseFireRate()
  {
    buffManager.IncreaseFireRateMultiplier(0.05f);
    Debug.LogError("Increase Fire Rate clicked");
    HidePopup();
  }

  public void AddTemporaryFireRateBoost()
  {
    buffManager.SetTemporaryFireRateBuff(0.005f, 10f);
    Debug.LogError("Increase Fire Rate Boost clicked");
    HidePopup();
  }

  // public void AddLaser()
  // {
  //   playerWeapon.AddLaser();
  //   HidePopup();
  // }
}
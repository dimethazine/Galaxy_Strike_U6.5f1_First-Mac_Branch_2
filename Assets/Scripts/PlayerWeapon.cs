using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class PlayerWeapon : MonoBehaviour
{
    // [SerializeField] GameObject laserPrefab; // prefab for new laser emitter

    // [SerializeField] Transform laserParent; // Parent object to keep heirarchy for lasers
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 250f;
    bool isFiring = false;
    [SerializeField] float fireRate = 5f; // Time between shots
    private float nextFireTime = 0f;
    BuffManager buffManager;


    private void Start()
    {
        Cursor.visible = false;
        // playerLeveling = GetComponent<PlayerLeveling>();
        buffManager = GetComponent<BuffManager>();
        if (buffManager == null)
        {
            Debug.LogError("PlayerWeapon.cs - BuffManager component is missing! Please attach it to the player.");
        }

        if (buffManager != null)
        {
            fireRate = buffManager.CurrentFireRate;
        }
    }


    private void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPoint();
        AimLasers();
    }
    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }

    void ProcessFiring()
    {

        if (buffManager == null)
        {
            Debug.LogWarning("PlayerWeapon.cs - BuffManager is null, skipping firing logic.");
            return;
        }

        if (isFiring && Time.time >= nextFireTime)
        {
            foreach (GameObject laser in lasers)
            {
                var particleSystem = laser.GetComponent<ParticleSystem>();
                if (particleSystem != null)
                {
                    particleSystem.Emit(1); // manually emit one particle per laser

                    var damageComponent = laser.GetComponent<DamageComponent>();

                    if (damageComponent != null)
                    {
                        damageComponent.SetDamage(Mathf.RoundToInt(buffManager.CurrentDamage));
                    }
                }
            }

            nextFireTime = Time.time + fireRate;

        }
        else if (!isFiring)
        {
            foreach (GameObject laser in lasers)
            {
                var emissionModule = laser.GetComponent<ParticleSystem>().emission;
                emissionModule.enabled = false;
            }
        }
    }

    public void AddLaser(GameObject newLaser)
    {
        var tempLasers = new GameObject[lasers.Length + 1];
        lasers.CopyTo(tempLasers, 0);
        tempLasers[lasers.Length] = newLaser;
        lasers = tempLasers;
        Debug.Log($"PlayerWeapon.cs - Added laser emitter: {newLaser.name}");
    }

    public void RemoveLaser(GameObject laserToRemove)
    {
        lasers = System.Array.FindAll(lasers, laser => laser != laserToRemove);
        Debug.Log($"PlayerWeapon.cs - Removed laser emitter: {laserToRemove.name}");
    }

    public void IncreaseDamage()
    {
        Debug.Log($"PlayerWeapon.cs - IncreasedFireRate() called");
        buffManager.IncreaseDamageMultiplier(0.2f);
        // if (buffManager != null)
        // {
        //     fireRate = Mathf.Max(0.1f, 0.5f - (buffManager.GetLevel() * 0.01f));
        //     Debug.Log($"PlayerWeapon.cs - Updated fire rate: {fireRate} seconds between shots.");
        // }
    }

    public void IncreaseFireRate()
    {
        buffManager.IncreaseFireRateMultiplier(0.1f);
        Debug.Log($"PlayerWeapon.cs - Fire rate updated to {fireRate}");
    }


    void MoveTargetPoint()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
        // foreach (GameObject laser in lasers)
        // {
        //     laser.transform.Rotate(targetPointPosition);
        // }

    }

    void MoveCrosshair()
    {
        crosshair.position = Input.mousePosition;
    }

    void AimLasers()
    {
        foreach (GameObject laser in lasers)
        {
            // Debug.Log($"Laser in array: {laser.name}");
            Vector3 fireDirection = targetPoint.position - this.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
    }
}

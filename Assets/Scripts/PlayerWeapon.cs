using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

public class PlayerWeapon : MonoBehaviour
{
    // [SerializeField] GameObject[] lasers;
    [SerializeField] GameObject laserPrefab; // prefab for new laser emitter
    [SerializeField] Transform laserParent; // Parent object to keep heirarchy for lasers
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 250f;
    [SerializeField] float laserSpacing = 5f;
    bool isFiring = false;
    [SerializeField] float fireRate = 5f; // Time between shots
    private float nextFireTime = 0f;
    [SerializeField] int laserCount = 2; // start with one laser
    private List<GameObject> lasers = new(); // track active lasers
    BuffManager buffManager;



    private void Start()
    {
        Cursor.visible = false;
        // isFiring = false;
        // playerLeveling = GetComponent<PlayerLeveling>();
        buffManager = GetComponent<BuffManager>();
        if (buffManager == null)
        {
            Debug.LogError("PlayerWeapon.cs - BuffManager component is missing! Please attach it to the player.");
        }
        GenerateLasers();
        // UpdateFireRate();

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

    public void AddLaser(GameObject newLaser) // called from buffmanager
    {
        // var tempLasers = new GameObject[lasers.Length + 1];
        // lasers.CopyTo(tempLasers, 0);
        // tempLasers[lasers.Length] = newLaser;
        // lasers = tempLasers;
        lasers.Add(newLaser);
        RepositionLasers();
        Debug.Log($"PlayerWeapon.cs - Added laser emitter: {newLaser.name}");
    }

    public void RemoveLaser(GameObject laserToRemove)
    {
        if (lasers.Contains(laserToRemove))
        {
            lasers.Remove(laserToRemove);
            RepositionLasers();
        }
    }

    public void LevelUp()
    {
        laserCount = Mathf.Min(laserCount + 1, 5); // Cap at 5 lasers total 
        GenerateLasers();
    }

    public void GenerateLasers()
    {
        // Destroy existing lasers
        foreach (var laser in lasers)
        {
            Destroy(laser);
        }
        lasers.Clear();

        for (int i = 0; i < laserCount; i++)
        {
            // Vector3 position = CalculateLaserPosition(i, laserCount); // TODO
            GameObject newLaser = Instantiate(laserPrefab, transform.position, Quaternion.identity, laserParent);
            lasers.Add(newLaser);
        }
        RepositionLasers();
        Debug.Log($"PlayerWeapon.cs - Generated {laserCount} lasers.");
    }

    private void RepositionLasers()
    {
        int total = lasers.Count;

        // Handle cases with 4 or fewer lasers (single row)
        if (total <= 4)
        {
            float startX = -((total - 1) / 2f) * laserSpacing;
            for (int i = 0; i < total; i++)
            {
                float xPosition = startX + (i * laserSpacing);
                lasers[i].transform.localPosition = new Vector3(xPosition, 3.5f, 0f); // Single row with Y = 3.5
            }
        }
        // Handle cases with 5 or 6 lasers (two rows)
        else if (total == 5 || total == 6)
        {
            // Determine row counts
            int topRowCount = 3; // Fixed 3 lasers for the top row
            int bottomRowCount = total - topRowCount; // Remaining lasers for the bottom row

            // Define Y positions for the rows
            float topRowY = 6f;
            float bottomRowY = 3f;

            // Calculate spacing for the top row
            float startXTop = -((topRowCount - 1) / 2f) * laserSpacing;
            for (int i = 0; i < topRowCount; i++)
            {
                float xPosition = startXTop + (i * laserSpacing);
                lasers[i].transform.localPosition = new Vector3(xPosition, topRowY, 0f); // Top row
            }

            // Calculate spacing for the bottom row (staggered for 5 lasers)
            float bottomRowSpacing = laserSpacing * 0.75f; // Adjust spacing for staggered alignment
            float startXBottom = -((bottomRowCount - 1) / 2f) * bottomRowSpacing;
            for (int i = 0; i < bottomRowCount; i++)
            {
                float xPosition = startXBottom + (i * bottomRowSpacing);
                lasers[topRowCount + i].transform.localPosition = new Vector3(xPosition, bottomRowY, 0f); // Bottom row
            }
        }

        Debug.Log($"PlayerWeapon.cs - Repositioned {total} lasers.");
    }

    // private Vector3 CalculateLaserPosition(int index, int total)
    // {
    //     // Center the lasers symmetrically
    //     float startX = -((total - 1) / 2f) * laserSpacing;
    //     float xPosition = startX + (index * laserSpacing);
    //     return new Vector3(xPosition, 0f, 0f); // adjust z or y axis as needed
    // }

    // public void RemoveLaser(GameObject laserToRemove)
    // {
    //     lasers = System.Array.FindAll(lasers, laser => laser != laserToRemove);
    //     Debug.Log($"PlayerWeapon.cs - Removed laser emitter: {laserToRemove.name}");
    // }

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
            Vector3 fireDirection = targetPoint.position - transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
    }
}

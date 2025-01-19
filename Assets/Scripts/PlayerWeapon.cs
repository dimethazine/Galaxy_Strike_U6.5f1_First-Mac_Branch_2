using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.ParticleSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance = 250f;
    bool isFiring = false;
    [SerializeField] float fireRate = 5f; // Time between shots
    private float nextFireTime = 0f;
    PlayerLeveling playerLeveling;

    private void Start()
    {
        Cursor.visible = false;
        playerLeveling = GetComponent<PlayerLeveling>();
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
        if (isFiring && Time.time >= nextFireTime)
        {
            foreach (GameObject laser in lasers)
            {
                var particleSystem = laser.GetComponent<ParticleSystem>();
                if (particleSystem != null)
                {
                    particleSystem.Emit(1); // manually emit one particle

                    var damageComponent = laser.GetComponent<DamageComponent>();
                    Debug.Log($"Laser fired with damage: {playerLeveling.GetCurrentDamage()}");

                    if (damageComponent != null)
                    {
                        damageComponent.SetDamage(playerLeveling.GetCurrentDamage());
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

    // void ProcessFiring()
    // {
    //     if (isFiring && Time.time >= nextFireTime)
    //     {
    //         foreach (GameObject laser in lasers)
    //         {
    //             var emissionModule = laser.GetComponent<ParticleSystem>().emission;
    //             emissionModule.enabled = isFiring;

    //             var damageComponent = laser.GetComponent<DamageComponent>();
    //             if (damageComponent != null)
    //             {
    //                 Debug.Log($"Laser damage set to: {playerLeveling.GetCurrentDamage()}");
    //                 damageComponent.SetDamage(playerLeveling.GetCurrentDamage());
    //             }
    //         }
    //         nextFireTime = Time.time + fireRate; // Cooldown timer
    //     }
    //     else if (!isFiring)
    //     {
    //         foreach (GameObject laser in lasers)
    //         {
    //             var emissionModule = laser.GetComponent<ParticleSystem>().emission;
    //             emissionModule.enabled = false;
    //         }
    //     }
    // }

    public void UpdateFireRate()
    {
        Debug.Log($"PlayerWeapon.cs - UpdateFireRate() called");
        if (playerLeveling != null)
        {
            fireRate = Mathf.Max(0.1f, 0.5f - (playerLeveling.GetLevel() * 0.01f));
            Debug.Log($"PlayerWeapon.cs - Updated fire rate: {fireRate} seconds between shots.");
        }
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

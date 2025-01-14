using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;
    [SerializeField] int hitPoints = 3;
    [SerializeField] int scoreValue = 10;
    Scoreboard scoreboard;

    private HealthManager healthManager;

    private void Awake()
    {
        if (scoreboard == null)
        {
            scoreboard = FindFirstObjectByType<Scoreboard>();
        }
        healthManager = new HealthManager(hitPoints, destroyedVFX, this.gameObject, scoreboard, scoreValue);
    }

    private void OnParticleCollision(GameObject other)
    {
        healthManager.ProcessHit();
    }

    // private void ProcessHit()
    // {
    //     hitPoints--;
    //     if (hitPoints <= 0)
    //     {
    //         Instantiate(destroyedVFX, transform.position, Quaternion.identity);
    //         Destroy(this.gameObject);
    //     }
    // }
}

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

    public void TakeDamage(int damage)
    {
        Debug.Log($"Enemy.cs - Enemy {name} taking {damage} damage.");
        healthManager.ProcessHit(damage);
    }

    private void OnParticleCollision(GameObject other)
    {
        Debug.Log($"Enemy.cs - Collision detected with: {other.name}");
        var damageComponent = other.GetComponent<DamageComponent>();
        if (damageComponent != null)
        {
            Debug.Log($"Enemy.cs - DamageComponent found on: {other.name}");
            int damage = damageComponent.GetDamage();
            TakeDamage(damage);
        }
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

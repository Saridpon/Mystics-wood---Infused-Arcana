
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    private int damage;

    public void Initialize(CharacterStats stats)
    {
        damage = (int)stats.damage;
        Destroy(gameObject, stats.bulletLifetime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponent<Health>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}

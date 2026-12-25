using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private CharacterStats stats;
    public CharacterStats BaseStats => stats;
    public float Damage { get; private set; }
    public float Speed { get; private set; }
    public float ShotCooldown { get; private set; }
    public float BulletSpeed { get; private set; }
    public float BulletLifetime { get; private set; }
    public float Luck => stats.luck;

    private void Awake() => Recalculate(System.Array.Empty<ItemData>());

    public void Recalculate(IEnumerable<ItemData> items)
    {
        Damage = stats.damage;
        Speed = stats.speed;
        ShotCooldown = stats.shotCooldown;
        BulletSpeed = stats.bulletSpeed;
        BulletLifetime = stats.bulletLifetime;
        int maxHealth = stats.maxHealth;

        foreach (var item in items)
        {
            if (item == null) continue;
            Damage += item.damageBonus;
            Speed += item.speedBonus;
            ShotCooldown -= item.fireRateBonus;
            BulletSpeed += item.bulletSpeed;
            BulletLifetime += item.bulletRange;
            maxHealth += item.maxHealthBonus;
        }

        ShotCooldown = Mathf.Max(0f, ShotCooldown);
        GetComponent<Health>().SetMaxHealth(maxHealth);
    }
}

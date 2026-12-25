using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Character Stats", fileName = "CharacterStats")]
public sealed class CharacterStats : ScriptableObject
{
    [Min(1)] public int maxHealth = 6;
    [Min(0)] public float speed = 3f;
    [Min(0)] public float damage = 1f;
    [Min(0)] public int contactDamage = 1;
    [Min(0)] public float shotCooldown = 0.8f;
    [Min(0)] public float bulletSpeed = 1f;
    [Min(0)] public float bulletLifetime = 1f;
    public float luck;
}

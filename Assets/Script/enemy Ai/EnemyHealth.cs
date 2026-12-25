using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private CharacterStats stats;
    public CharacterStats Stats => stats;
    public float health { get; private set; }

    private void Awake() => health = stats.maxHealth;

    float burnRemaining, nextTick;

    public void Burn()
    {
        if (burnRemaining <= 0) nextTick = .5f;
        burnRemaining = 3f;
    }

    void Update()
    {
        if (burnRemaining <= 0 || health <= 0) return;
        burnRemaining -= Time.deltaTime;
        nextTick -= Time.deltaTime;
        while (nextTick <= .0001f && health > 0)
        {
            takingDamage(1);
            nextTick += .5f;
        }
    }

    public void takingDamage(float amount)
    {
        health -= amount;
        if (health > 0) return;

        var kind = JournalEntry.Kind.Skeleton;
        if (TryGetComponent<Thornveil>(out _))
            kind = JournalEntry.Kind.Thornveil;
        else if (TryGetComponent<SpearFrog>(out _))
            kind = JournalEntry.Kind.SpearFrog;
        else if (TryGetComponent<EnemyShooter>(out var shooter))
            kind = shooter.splitVolley ? JournalEntry.Kind.Shooter : JournalEntry.Kind.Marksman;
        JournalEntry.Discover(kind);
        Destroy(gameObject);
    }
}





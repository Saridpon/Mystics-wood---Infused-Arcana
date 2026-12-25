using UnityEngine;
using System;


public class Health : MonoBehaviour
{
    [Header("Health")]
    private int maxHealth;
    private int contactDamage = 1;
    private int currentHealth;
    [SerializeField] private int hardCapHealth = 24;

    public float iFrame = 1.5f;

    float invinceCooldown;

    bool isCollide;
    public CapsuleCollider playerCollider;


    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;

    public event Action OnHealthChanged;

    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Clamp(value, 1, hardCapHealth);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke();
    }

    private void Awake()
    {
        maxHealth = Mathf.Clamp(GetComponent<PlayerStats>().BaseStats.maxHealth, 1, hardCapHealth);
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke();

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke();
    }

    // เพิ่ม Max HP และเติมเลือดตามจำนวนที่ต้องการ
    public void AddMaxHealth(int amount, bool healNewHealth = true)
    {
        maxHealth += amount;

        if (healNewHealth)
        {
            currentHealth += amount;
        }

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke();
    }

    // ใช้กรณีเพิ่ม Max HP อย่างเดียว
    public void IncreaseMaxHealth(int amount)
    {
        if(maxHealth + amount > hardCapHealth)
        {
            Debug.Log("Cannot increase max health beyond hard cap.");
            return;
        }else{

        maxHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke();
        }
    }

    private void Die()
    {
        RunResult.Show(won: false);
    }
    public void Update()
    {
        if (currentHealth <= 0) return;
        if(Input.GetKeyDown(KeyCode.H))
        {
            Heal(1);
        }
        while (isCollide && Time.time > invinceCooldown)
        {
            invinceCooldown = Time.time + iFrame;

             TakeDamage(contactDamage);

            Physics.IgnoreLayerCollision(
                LayerMask.NameToLayer("Player"),
                LayerMask.NameToLayer("Enemies"),
                true
            );
        }

        // Turn collision back on after iFrame expires
        if (Time.time >= invinceCooldown)
        {
            Physics.IgnoreLayerCollision(
                LayerMask.NameToLayer("Player"),
                LayerMask.NameToLayer("Enemies"),
                false
            );
        }

        
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemies"))
        {
            contactDamage = collision.gameObject.TryGetComponent<EnemyHealth>(out var enemy)
                ? enemy.Stats.contactDamage : 1;
            isCollide = true;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemies"))
        {
            isCollide = false;
        }
    }
}
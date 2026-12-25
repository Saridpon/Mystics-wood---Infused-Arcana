using System.Collections.Generic;
using UnityEngine;

public class BulletShotMovement : MonoBehaviour
{
    public float velX, velY;
    [SerializeField] private AudioClip bulletHitSound;
    public AudioSource audioSource;
    static readonly List<BulletShotMovement> resting = new();
    Rigidbody body;
    float damage, age, lifetime;
    int count = 1;
    bool charged, stopped, spent, burning;
    Vector3 initialScale, previous;
    const float StopTime = 1.5f;
    const int Limit = 5;

    public void Initialize(float x, float y, float shotDamage, float duration, bool tattoo = false)
    {
        body = GetComponent<Rigidbody>();
        previous = body.position;
        initialScale = transform.localScale;
        damage = shotDamage;
        charged = tattoo;
        lifetime = tattoo ? Mathf.Max(8, duration + 7) : duration;
        velX = x;
        velY = y;
        if (charged)
        {
            body.useGravity = false;
            FireWall.Tint(GetComponent<Renderer>(), new Color(.66f,.22f,1));
        }
        Move();
    }

    void Move()
    {
        float factor = charged ? .6f * Mathf.Clamp01(1 - age / StopTime) : 1;
        body.linearVelocity = new Vector3(velX * factor, charged ? 0 : body.linearVelocity.y, velY * factor);
    }

    void OnDisable() => resting.Remove(this);

    void FixedUpdate()
    {
        if (!body || spent) return;
        age += Time.fixedDeltaTime;
        if (age >= lifetime) { Consume(); return; }
        if (!stopped)
        {
            CheckFire(body.position);
            foreach (var target in resting)
            {
                if (!target || target.spent) continue;
                Vector3 step = body.position - previous;
                float t = Mathf.Clamp01(Vector3.Dot(target.body.position - previous, step) /
                    Mathf.Max(.000001f, step.sqrMagnitude));
                float radius = (transform.lossyScale.x + target.transform.lossyScale.x) * .5f;
                if ((previous + t * step - target.body.position).sqrMagnitude > radius * radius) continue;
                target.Absorb(this);
                return;
            }
            previous = body.position;
            if (charged && age >= StopTime)
            {
                stopped = true;
                resting.Add(this);
            }
        }
        Move();
    }

    void CheckFire(Vector3 end)
    {
        if (!burning && FireWall.Crosses(previous, end)) Ignite();
    }

    void Ignite()
    {
        burning = true;
        FireWall.Tint(GetComponent<Renderer>(), new Color(1,.27f,.03f));
    }

    void Consume()
    {
        spent = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    void Absorb(BulletShotMovement shot)
    {
        if (shot.burning) Ignite();
        damage += .75f * shot.damage;
        shot.Consume();
        age = StopTime;
        transform.localScale = initialScale * (1 + .2f * count);
        if (++count < Limit) return;

        var hit = new HashSet<EnemyHealth>();
        foreach (var c in Physics.OverlapSphere(body.position, 2.5f))
        {
            var enemy = c.GetComponentInParent<EnemyHealth>();
            if (enemy && hit.Add(enemy)) Hit(enemy);
        }
        FireWall.Burst(body.position, GetComponent<Renderer>(), burning);
        Consume();
    }

    void Hit(EnemyHealth enemy)
    {
        enemy.takingDamage(damage);
        if (burning && enemy.health > 0) enemy.Burn();
    }

    void OnTriggerEnter(Collider other)
    {
        if (spent || !body) return;
        var enemy = other.GetComponentInParent<EnemyHealth>();
        if (!enemy) return;
        CheckFire(body.position);
        if (bulletHitSound) AudioSource.PlayClipAtPoint(bulletHitSound, transform.position);
        Hit(enemy);
        Consume();
    }
}

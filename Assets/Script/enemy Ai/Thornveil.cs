using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyHealth), typeof(CapsuleCollider), typeof(Rigidbody))]
public sealed class Thornveil : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private GameObject bulletPrefab;
    EnemyHealth life;
    CharacterStats Stats => life.Stats;
    RoomStateCheck room;
    Health player;
    Vector3 center;
    float safeUntil;
    bool fighting;
    const float Edge = 4.75f;
    static readonly Color Rose = new Color(1f, .26f, .42f);

    void Awake()
    {
        life = GetComponent<EnemyHealth>();
        room = GetComponentInParent<RoomStateCheck>();
        center = transform.position;
        GetComponent<CapsuleCollider>().enabled = false;
    }

    Vector3 Target
    {
        get
        {
            var p = player.transform.position;
            p.y = center.y;
            return p;
        }
    }

    bool Inside(Vector3 p) => Mathf.Abs(p.x - center.x) < Edge && Mathf.Abs(p.z - center.z) < Edge;

    IEnumerator Start()
    {
        player = FindFirstObjectByType<Health>();
        if (Camera.main) body.transform.rotation = Camera.main.transform.rotation;
        while (!player || !Inside(Target) || (room && !room.isRoomActive))
            yield return null;

        GetComponent<CapsuleCollider>().enabled = true;
        fighting = true;
        var ui = FindFirstObjectByType<BossUI>(FindObjectsInactive.Include);
        if (ui) ui.Show(life);
        safeUntil = Time.time + 1.3f;
        yield return new WaitForSeconds(1.25f);
        int turn = 0;
        while (player)
        {
            bool enraged = life.health <= Stats.maxHealth * .5f;
            switch (turn++ % 3)
            {
                case 0: yield return Volley(false, enraged); break;
                case 1: yield return Pounce(); break;
                case 2: yield return Volley(true, enraged); break;
            }
            body.color = Color.white;
            yield return new WaitForSeconds(Stats.shotCooldown);
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (fighting && player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
            Hit(Stats.contactDamage);
    }

    void Hit(int damage)
    {
        if (Time.time < safeUntil || damage < 1) return;
        safeUntil = Time.time + Mathf.Max(1.2f, player.iFrame);
        player.TakeDamage(damage);
    }

    LineRenderer Mark(Vector3 from, Vector3 to, float width, Color color)
    {
        var line = new GameObject("Thorn").AddComponent<LineRenderer>();
        line.transform.SetParent(transform, false);
        line.sharedMaterial = body.sharedMaterial;
        line.startColor = line.endColor = color;
        line.startWidth = line.endWidth = width;
        line.numCapVertices = 6;
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        return line;
    }

    IEnumerator Volley(bool crown, bool enraged)
    {
        body.color = new Color(1f, .65f, .75f);
        var origin = transform.position;
        var aim = (Target - origin).normalized;
        if (aim == Vector3.zero) aim = Vector3.forward;
        int count = crown ? (enraged ? 10 : 8) : (enraged ? 5 : 3);
        var rays = new LineRenderer[count];
        for (int i = 0; i < count; i++)
        {
            // Leave a gap facing the player in the circular pattern.
            float angle = crown ? (i + .5f) * 360f / count : (i - count / 2) * 25f;
            var direction = Quaternion.AngleAxis(angle, Vector3.up) * aim;
            rays[i] = Mark(origin, origin + direction * 1.6f, .055f, Color.yellow);
        }
        yield return new WaitForSeconds(.95f);
        foreach (var ray in rays)
        {
            var direction = (ray.GetPosition(1) - origin).normalized;
            Destroy(ray.gameObject);
            StartCoroutine(Thorn(origin, direction));
        }
    }

    IEnumerator Thorn(Vector3 origin, Vector3 dir)
    {
        var bullet = Instantiate(bulletPrefab, origin, Quaternion.identity, transform);
        for (float t = 0; t < Stats.bulletLifetime && player; t += Time.deltaTime)
        {
            var p = origin + dir * (Stats.bulletSpeed * t);
            if (!Inside(p)) break;
            bullet.transform.position = p;
            if (Vector3.Distance(p, Target) < .42f)
            {
                Hit(Mathf.RoundToInt(Stats.damage));
                break;
            }
            yield return null;
        }
        Destroy(bullet);
    }

    IEnumerator Pounce()
    {
        var start = transform.position;
        var end = Target + (Target - start).normalized * 1.2f - center;
        end.x = Mathf.Clamp(end.x, -3.8f, 3.8f);
        end.z = Mathf.Clamp(end.z, -3.8f, 3.8f);
        end += center;
        var lane = Mark(start, end, 1.44f, new Color(1, .2f, .3f, .45f));
        body.color = Rose;
        yield return new WaitForSeconds(1.15f);
        Destroy(lane.gameObject);
        while (transform.position != end)
        {
            transform.position = Vector3.MoveTowards(transform.position, end, Mathf.Max(.1f, Stats.speed) * Time.fixedDeltaTime);
            yield return new WaitForFixedUpdate();
        }
    }
}

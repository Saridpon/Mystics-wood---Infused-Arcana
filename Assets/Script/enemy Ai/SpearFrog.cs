using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyHealth), typeof(LineRenderer))]
public sealed class SpearFrog : MonoBehaviour
{
    [SerializeField, Min(0.5f)] float range = 5f;
    [SerializeField, Min(0.1f)] float windup = 0.55f;
    [SerializeField, Min(1f)] float slideSpeed = 10f;
    [SerializeField, Min(0f)] float recovery = 1.4f;
    [SerializeField, Min(0f)] float maxLead = 2.5f;

    enum Phase { Approach, Windup, Slide, Recovery }
    Phase phase;
    NavMeshAgent agent;
    RoomStateCheck room;
    Rigidbody player;
    LineRenderer warning;
    Vector3 direction;
    float remaining, timer;

    void Awake()
    {
        room = GetComponentInParent<RoomStateCheck>();
        agent = GetComponent<NavMeshAgent>();
        agent.speed = GetComponent<EnemyHealth>().Stats.speed;
        warning = GetComponent<LineRenderer>();
        warning.enabled = false;
    }

    void Start() => player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Rigidbody>();

    void Update()
    {
        if (Time.deltaTime <= 0f) return;
        if (!player || (room && !room.isRoomActive))
        {
            if (agent.enabled) agent.enabled = false;
            warning.enabled = false;
            phase = Phase.Approach;
            return;
        }

        if (!agent.enabled) agent.enabled = true;
        if (!agent.isOnNavMesh) return;

        timer -= Time.deltaTime;
        switch (phase)
        {
            case Phase.Approach:
                Vector3 offset = player.position - transform.position;
                offset.y = 0;
                if (offset.magnitude > range || agent.Raycast(player.position, out _))
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.position);
                    return;
                }
                Aim(offset);
                break;
            case Phase.Windup:
                if (timer > 0) return;
                warning.enabled = false;
                phase = Phase.Slide;
                break;
            case Phase.Slide:
                float distance = Mathf.Min(remaining, slideSpeed * Time.deltaTime);
                agent.Move(direction * distance);
                remaining -= distance;
                if (remaining > 0) return;
                timer = recovery;
                phase = Phase.Recovery;
                break;
            case Phase.Recovery:
                if (timer <= 0) phase = Phase.Approach;
                break;
        }
    }

    void Aim(Vector3 offset)
    {
        agent.ResetPath();
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        Vector3 velocity = player.linearVelocity;
        velocity.y = 0;
        float arrival = windup + offset.magnitude / slideSpeed;
        Vector3 aim = offset + Vector3.ClampMagnitude(velocity * arrival, maxLead);
        direction = aim.sqrMagnitude > 0.001f ? aim.normalized : offset.normalized;
        remaining = Mathf.Min(range, aim.magnitude + 0.6f);

        // Lock the endpoint before the warning so the player can sidestep.
        Vector3 origin = transform.position;
        if (agent.Raycast(origin + direction * remaining, out var hit))
            remaining = Mathf.Clamp(Vector3.Dot(hit.position - origin, direction) - 0.05f, 0, remaining);

        warning.SetPosition(0, origin);
        warning.SetPosition(1, origin + direction * remaining);
        warning.enabled = true;
        timer = windup;
        phase = Phase.Windup;
    }
}

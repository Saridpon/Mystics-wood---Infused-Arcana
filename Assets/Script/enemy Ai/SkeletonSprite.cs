using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
public sealed class SkeletonSprite : MonoBehaviour
{
    NavMeshAgent agent;
    Animator animator;
    Camera view;
    string facing;
    bool walking;

    void Awake()
    {
        agent = GetComponentInParent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        facing = null;
    }

    void LateUpdate()
    {
        if (!view || !view.isActiveAndEnabled) view = Camera.main;
        if (view) transform.rotation = view.transform.rotation;

        Vector3 velocity = agent && agent.isActiveAndEnabled && agent.isOnNavMesh
            ? agent.velocity : Vector3.zero;
        Vector2 motion = new Vector2(velocity.x, velocity.z);
        bool moving = motion.sqrMagnitude > (walking ? 0.0025f : 0.01f);
        string next = facing ?? "Front";
        if (moving)
        {
            // Keep the current axis near diagonals to avoid flickering.
            bool horizontal = next == "Left" || next == "Right";
            if (Mathf.Abs(motion.x) > Mathf.Abs(motion.y) * (horizontal ? 0.85f : 1.15f))
                next = motion.x > 0 ? "Right" : "Left";
            else
                next = motion.y > 0 ? "Back" : "Front";
        }

        if (next != facing || moving != walking)
            animator.Play(next, 0, 0f);
        animator.speed = moving ? Mathf.Clamp(motion.magnitude / 2.5f, 0.6f, 1.6f) : 0f;
        facing = next;
        walking = moving;
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyShooter : MonoBehaviour
{
    public Transform player;
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public bool splitVolley;
    [SerializeField, Min(0.2f)] private float followUpDelay = 0.65f;

    private IEnumerator Start()
    {
        var stats = GetComponent<EnemyHealth>().Stats;
        var agent = GetComponent<NavMeshAgent>();
        if (!player)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (agent && splitVolley)
            agent.stoppingDistance = 3.5f;

        while (player)
        {
            yield return new WaitForSeconds(stats.shotCooldown);
            if (!player || !isActiveAndEnabled) continue;
            Vector3 origin = shootPoint.position;
            Vector3 aim = player.position - origin;
            aim.y = 0;
            if (aim.sqrMagnitude < 0.01f) continue;
            aim.Normalize();

            if (splitVolley)
            {
                // Lock the whole volley to the original lane so a sidestep dodges the follow-up.
                if (agent && agent.isOnNavMesh) agent.isStopped = true;
                Fire(origin, Quaternion.AngleAxis(-24, Vector3.up) * aim, stats, .45f);
                Fire(origin, Quaternion.AngleAxis(24, Vector3.up) * aim, stats, .45f);
                yield return new WaitForSeconds(followUpDelay);
                if (agent && agent.isOnNavMesh) agent.isStopped = false;
                if (!player || !isActiveAndEnabled) continue;
            }

            Fire(origin, aim, stats, splitVolley ? .6f : 1f);
        }
    }

    private void Fire(Vector3 origin, Vector3 direction, CharacterStats stats, float speedScale)
    {
        var shot = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));
        shot.GetComponent<EnemyProjectile>().Initialize(stats);
        shot.GetComponent<Rigidbody>().linearVelocity = direction * (stats.bulletSpeed * speedScale);
    }
}

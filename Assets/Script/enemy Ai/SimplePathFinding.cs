using UnityEngine;
using UnityEngine.AI;

public class SimplePathFinding : MonoBehaviour
{
    public Transform target;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = GetComponent<EnemyHealth>().Stats.speed;
        if (!target) target = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void Update()
    {
        if (target != null)
        {
            agent.SetDestination(target.position);
        }
    }
}
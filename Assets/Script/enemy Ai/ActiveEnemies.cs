using UnityEngine;
using UnityEngine.AI;

public class ActiveEnemies : MonoBehaviour
{
    public RoomStateCheck roomStateCheck;
    public SimplePathFinding pathfinding;
    public EnemyShooter enemyShooter;
    public NavMeshAgent agent;

    private void OnAwake()
    {
        roomStateCheck = GetComponentInParent<RoomStateCheck>();
        pathfinding = GetComponent<SimplePathFinding>();   
        enemyShooter = GetComponent<EnemyShooter>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (roomStateCheck.isRoomActive)
        {
            pathfinding.enabled = true;
            agent.enabled = true;
            if (enemyShooter != null){
            enemyShooter.enabled = true;
            }
        }
    }
}

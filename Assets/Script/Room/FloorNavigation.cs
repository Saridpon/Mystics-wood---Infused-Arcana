using Unity.AI.Navigation;
using UnityEngine;

// Build once from the floor colliders, before any room wakes its enemies.
// An editor bake can replace this step without changing the room scripts.
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(NavMeshSurface))]
public sealed class FloorNavigation : MonoBehaviour
{
    void Start()
    {
        var surface = GetComponent<NavMeshSurface>();
        if (!surface.navMeshData)
        {
            Physics.SyncTransforms();
            surface.BuildNavMesh();
        }
    }
}

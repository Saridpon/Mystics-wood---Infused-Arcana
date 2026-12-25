using Unity.Cinemachine;
using UnityEngine;

public class TeleportBetweenRoom : MonoBehaviour
{
    public Transform teleportTarget;

    // Grid cell and side of a generated door. Zero in hand-made scenes.
    [HideInInspector] public Vector2Int cell, direction;

    private void OnTriggerEnter(Collider other)
    {
        if (!teleportTarget || !other.CompareTag("Player") || !other.attachedRigidbody)
            return;

        var player = other.attachedRigidbody;
        RoomTransition.Begin(player, () =>
        {
            if (!player || !teleportTarget) return null;
            var destination = teleportTarget.position;
            destination.y = player.position.y;
            var delta = destination - player.position;
            player.position = destination;
            CinemachineCore.OnTargetObjectWarped(player.transform, delta);

            var room = teleportTarget.root.GetComponentInChildren<RoomTrigger>();
            if (room && room.mapManager) room.mapManager.EnterRoom(room.roomPosition);
            return null;
        });
    }
}

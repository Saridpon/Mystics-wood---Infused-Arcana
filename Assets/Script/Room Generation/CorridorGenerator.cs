using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Builds the walls, gates and corridors around spawned rooms, in the SetroomTest style.</summary>
[Serializable]
public sealed class CorridorGenerator
{
    [Tooltip("Wall with an opening, the path and its portal. Built facing +Z from the centre of a room tile.")]
    public GameObject corridorPrefab;
    [Tooltip("Gate that closes the opening during a fight. Must be tagged Door.")]
    public GameObject doorPrefab;
    [Tooltip("Solid wall for sides without a door.")]
    public GameObject blockedDoorPrefab;
    [Tooltip("The Boss Room's way down to the next floor, including its gate.")]
    public GameObject floorExitPrefab;

    public bool IsComplete => corridorPrefab && doorPrefab && blockedDoorPrefab && floorExitPrefab;

    readonly Dictionary<(Vector2Int cell, Vector2Int direction), TeleportBetweenRoom> portals = new();

    public void Clear() => portals.Clear();

    public void BuildEdges(DungeonRoom room, Transform parent, float tileSize)
    {
        var cells = room.Cells.ToList();
        bool needsExit = room.roomType == RoomType.Boss;
        foreach (var cell in cells)
            foreach (var direction in DungeonLayoutGenerator.Directions)
            {
                if (cells.Contains(cell + direction)) continue;

                var edge = new GameObject("Edge " + direction).transform;
                edge.SetParent(parent, false);
                var offset = cell - room.position;
                edge.localPosition = new Vector3(offset.x, 0, offset.y) * tileSize;
                edge.localRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.y));

                if (room.HasDoorAt(cell, direction))
                {
                    var portal = UnityEngine.Object.Instantiate(corridorPrefab, edge).GetComponentInChildren<TeleportBetweenRoom>();
                    portal.cell = cell;
                    portal.direction = direction;
                    portals.Add((cell, direction), portal);
                    var target = room.doors.Find(door => door.cell == cell && door.direction == direction).target;
                    TintPath(portal.transform.parent, room.roomType is RoomType.Normal or RoomType.Start ? target : room);
                    UnityEngine.Object.Instantiate(doorPrefab, edge);
                }
                else if (needsExit)
                {
                    UnityEngine.Object.Instantiate(floorExitPrefab, edge);
                    needsExit = false;
                }
                else
                    UnityEngine.Object.Instantiate(blockedDoorPrefab, edge);
            }
    }

    /// <summary>Paths to and from a special room take the look of its floor, as in SetroomTest.</summary>
    static void TintPath(Transform passage, DungeonRoom special)
    {
        if (special.roomType is RoomType.Normal or RoomType.Start) return;
        var path = passage.Find("Path");
        var floor = special.roomData.roomPrefab.transform.Find("floor");
        if (!path || !floor || !path.TryGetComponent<SpriteRenderer>(out var pathLook) || !floor.TryGetComponent<SpriteRenderer>(out var floorLook)) return;
        pathLook.sprite = floorLook.sprite;
        pathLook.color = floorLook.color;
        pathLook.sharedMaterial = floorLook.sharedMaterial;
    }

    /// <summary>The corridor prefab's portal points at its own arrival spot, so linking a pair swaps the two.</summary>
    public void LinkPortals()
    {
        foreach (var (key, portal) in portals)
        {
            if (key.direction != Vector2Int.up && key.direction != Vector2Int.right) continue;
            var other = portals[(key.cell + key.direction, -key.direction)];
            (portal.teleportTarget, other.teleportTarget) = (other.teleportTarget, portal.teleportTarget);
        }
    }
}

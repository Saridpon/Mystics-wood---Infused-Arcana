using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>A doorway: the grid cell it is in, the side it faces, and the room behind it.</summary>
public readonly struct DungeonDoor
{
    public readonly Vector2Int cell, direction;
    public readonly DungeonRoom target;

    public DungeonDoor(Vector2Int cell, Vector2Int direction, DungeonRoom target)
    {
        this.cell = cell;
        this.direction = direction;
        this.target = target;
    }
}

/// <summary>One room of a generated floor. Holds no scene objects.</summary>
public sealed class DungeonRoom
{
    public Vector2Int position;
    public RoomData roomData;
    public RoomType roomType;
    public int distance;        // doors walked from the Start Room
    public int branchLength;    // place in its own branch, counted from 1
    public int branchLimit;
    public readonly List<DungeonDoor> doors = new();

    public IEnumerable<Vector2Int> Cells =>
        RoomTrigger.Cells(roomData.shape).Select(cell => position + cell);

    public bool HasDoorAt(Vector2Int cell, Vector2Int direction) =>
        doors.Exists(door => door.cell == cell && door.direction == direction);
}

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>The layout of one floor: rooms, the cells they fill and how they connect.</summary>
public sealed class DungeonData
{
    public readonly List<DungeonRoom> rooms = new();
    readonly Dictionary<Vector2Int, DungeonRoom> cells = new();

    public DungeonRoom Start => rooms[0];
    public DungeonRoom Boss => rooms.Find(room => room.roomType == RoomType.Boss);
    public IEnumerable<DungeonRoom> DeadEnds => rooms.Where(room => room != Start && room.doors.Count == 1);

    public bool IsFree(Vector2Int cell) => !cells.ContainsKey(cell);

    public void Add(DungeonRoom room)
    {
        foreach (var cell in room.Cells) cells.Add(cell, room);
        rooms.Add(room);
    }

    /// <summary>Swaps a dead end for a 1x1 preset, keeping the cell its door is in.</summary>
    public void Replace(DungeonRoom deadEnd, RoomData preset)
    {
        foreach (var cell in deadEnd.Cells) cells.Remove(cell);
        deadEnd.position = deadEnd.doors[0].cell;
        deadEnd.roomData = preset;
        deadEnd.roomType = preset.roomType;
        cells.Add(deadEnd.position, deadEnd);
    }

    public static void Connect(DungeonRoom from, Vector2Int cell, Vector2Int direction, DungeonRoom to)
    {
        from.doors.Add(new DungeonDoor(cell, direction, to));
        to.doors.Add(new DungeonDoor(cell + direction, -direction, from));
    }

    public void MeasureDistances()
    {
        foreach (var room in rooms) room.distance = -1;
        Start.distance = 0;
        var queue = new Queue<DungeonRoom>();
        queue.Enqueue(Start);
        while (queue.Count > 0)
        {
            var room = queue.Dequeue();
            foreach (var door in room.doors)
            {
                if (door.target.distance >= 0) continue;
                door.target.distance = room.distance + 1;
                queue.Enqueue(door.target);
            }
        }
    }

    /// <summary>Returns what is wrong with this floor, or null when it is playable.</summary>
    public string FindProblem()
    {
        if (Start.doors.Count != 4) return "the Start Room does not open in four directions";
        if (rooms.Sum(room => room.Cells.Count()) != cells.Count) return "rooms overlap";

        foreach (var room in rooms)
            foreach (var door in room.doors)
            {
                if (!cells.TryGetValue(door.cell, out var owner) || owner != room) return "a door is outside its room";
                if (!cells.TryGetValue(door.cell + door.direction, out var next) || next != door.target
                    || !next.HasDoorAt(door.cell + door.direction, -door.direction)) return "a door leads nowhere";
                if (!room.roomData.HasDoor(door.direction)) return "a door is on a side its preset does not allow";
            }

        MeasureDistances();
        if (rooms.Exists(room => room.distance < 0)) return "a room cannot be reached";
        if (rooms.Count(room => room.roomType == RoomType.Boss) != 1) return "there is not exactly one Boss Room";
        if (Boss.distance != rooms.Max(room => room.distance)) return "the Boss Room is not the farthest room";
        if (rooms.Exists(room => room != Start && room.roomType != RoomType.Normal && room.doors.Count != 1))
            return "a special room is not a dead end";
        return null;
    }
}

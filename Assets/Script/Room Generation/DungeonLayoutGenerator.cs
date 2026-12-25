using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public sealed class FloorSettings
{
    [Header("Generation")]
    [Min(5)] public int minimumRoomCount = 12;
    [Min(5)] public int maximumRoomCount = 16;
    [Range(0f, 1f)] public float branchChance = .35f;
    [Min(2)] public int maximumBranchLength = 4;

    [Header("Room Weights")]
    [Min(0f)] public float normalRoomWeight = 70f;
    [Min(0f)] public float horizontalRoomWeight = 10f;
    [Min(0f)] public float verticalRoomWeight = 10f;
    [Min(0f)] public float largeRoomWeight = 5f;
    [Min(0f)] public float lShapedRoomWeight = 5f;

    [Header("Special Rooms (chance per dead end)")]
    [Range(0f, 1f)] public float itemRoomChance = .3f;
    [Range(0f, 1f)] public float shopChance = .25f;

    [Header("Room Presets")]
    [Tooltip("RoomID assets. Any shape can be added here without code changes.")]
    public RoomData[] normalRooms;

    public float Weight(RoomTrigger.Shape shape) => shape switch
    {
        RoomTrigger.Shape.Wide => horizontalRoomWeight,
        RoomTrigger.Shape.Tall => verticalRoomWeight,
        RoomTrigger.Shape.Square => largeRoomWeight,
        RoomTrigger.Shape.Elbow => lShapedRoomWeight,
        _ => normalRoomWeight
    };
}

/// <summary>Turns settings and a seed into a floor layout. Never touches the scene or UnityEngine.Random.</summary>
public sealed class DungeonLayoutGenerator
{
    public static readonly Vector2Int[] Directions =
        { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    readonly FloorSettings settings;
    readonly RoomData start, boss, item, shop;
    readonly System.Random random;
    DungeonData data;

    public DungeonLayoutGenerator(FloorSettings settings, RoomData start, RoomData boss, RoomData item, RoomData shop, int seed)
    {
        this.settings = settings;
        this.start = start;
        this.boss = boss;
        this.item = item;
        this.shop = shop;
        random = new System.Random(seed);
    }

    /// <summary>Gives every floor its own seed while keeping the whole run tied to the main one.</summary>
    public static int FloorSeed(int seed, int floor)
    {
        unchecked
        {
            uint hash = (uint)seed + (uint)(floor + 1) * 0x9E3779B9u;
            hash = (hash ^ (hash >> 16)) * 0x85EBCA6Bu;
            hash = (hash ^ (hash >> 13)) * 0xC2B2AE35u;
            return (int)(hash ^ (hash >> 16));
        }
    }

    public DungeonData Generate(int maximumAttempts)
    {
        int maximum = Mathf.Max(settings.minimumRoomCount, settings.maximumRoomCount);
        for (int attempt = 0; attempt < maximumAttempts; attempt++)
            if (GrowRooms(random.Next(settings.minimumRoomCount, maximum + 1)) && PlaceSpecialRooms() && data.FindProblem() == null)
                return data;

        Debug.LogWarning($"No branching layout found in {maximumAttempts} attempts, using a plain cross of {settings.minimumRoomCount} rooms.");
        return GrowCross() && PlaceSpecialRooms() && data.FindProblem() == null ? data : null;
    }

    void Begin()
    {
        data = new DungeonData();
        data.Add(new DungeonRoom { roomData = start, roomType = RoomType.Start });
    }

    bool GrowRooms(int target)
    {
        Begin();
        var heads = new List<DungeonRoom>();
        foreach (var direction in Directions)
        {
            var first = Grow(data.Start, direction);
            if (first == null) return false;
            heads.Add(BeginBranch(first));
        }

        // Every pass adds a room, ends a path or gives up, so this always finishes.
        while (data.rooms.Count < target)
        {
            if (heads.Count == 0)
            {
                // Branch only off rooms a path runs through, so no branch outgrows its limit.
                var branch = Shuffle(data.rooms.Where(room => room != data.Start && room.doors.Count > 1))
                    .Select(room => Grow(room)).FirstOrDefault(room => room != null);
                if (branch == null) return false;
                heads.Add(BeginBranch(branch));
                continue;
            }

            int index = random.Next(heads.Count);
            var head = heads[index];
            var next = head.branchLength < head.branchLimit ? Grow(head) : null;
            if (next == null)
            {
                heads.RemoveAt(index);
                continue;
            }
            next.branchLength = head.branchLength + 1;
            next.branchLimit = head.branchLimit;
            heads[index] = next;

            if (data.rooms.Count < target && random.NextDouble() < settings.branchChance)
            {
                var side = Grow(head);
                if (side != null) heads.Add(BeginBranch(side));
            }
        }
        return true;
    }

    DungeonRoom BeginBranch(DungeonRoom room)
    {
        room.branchLength = 1;
        room.branchLimit = random.Next(1, settings.maximumBranchLength + 1);
        return room;
    }

    /// <summary>Adds one room next to an existing one, or returns null when nothing fits.</summary>
    DungeonRoom Grow(DungeonRoom origin, Vector2Int? only = null)
    {
        var cells = origin.Cells.ToList();
        var openings =
            from cell in cells
            from direction in Directions
            where (only == null || direction == only) && origin.roomData.HasDoor(direction)
                && RoomTrigger.IsOuterEdge(origin.roomData.shape, cell - origin.position, direction)
                && data.IsFree(cell + direction)
            select (cell, direction);

        foreach (var (cell, direction) in Shuffle(openings))
        {
            var entry = cell + direction;
            var fits = (
                from preset in settings.normalRooms
                where preset.HasDoor(-direction)
                from offset in RoomTrigger.Cells(preset.shape)
                where RoomTrigger.IsOuterEdge(preset.shape, offset, -direction)
                    && RoomTrigger.Cells(preset.shape).All(part => data.IsFree(entry - offset + part))
                select (preset, position: entry - offset)).ToList();
            if (!Pick(fits, out var choice)) continue;

            var room = new DungeonRoom { roomData = choice.preset, position = choice.position };
            data.Add(room);
            DungeonData.Connect(origin, cell, direction, room);
            return room;
        }
        return null;
    }

    /// <summary>Weighs shapes first, so adding more presets of one shape does not make it more common.</summary>
    bool Pick(List<(RoomData preset, Vector2Int position)> fits, out (RoomData preset, Vector2Int position) choice)
    {
        choice = default;
        var shapes = fits.GroupBy(fit => RoomTrigger.Cells(fit.preset.shape))
            .Select(group => (options: group.ToList(), weight: settings.Weight(group.First().preset.shape)))
            .Where(group => group.weight > 0).ToList();
        if (shapes.Count == 0) return false;

        double roll = random.NextDouble() * shapes.Sum(group => (double)group.weight);
        var picked = shapes[^1];
        foreach (var group in shapes)
        {
            roll -= group.weight;
            if (roll >= 0) continue;
            picked = group;
            break;
        }
        choice = picked.options[random.Next(picked.options.Count)];
        return true;
    }

    /// <summary>Safe fallback: four straight arms of 1x1 rooms.</summary>
    bool GrowCross()
    {
        var single = settings.normalRooms.FirstOrDefault(room =>
            RoomTrigger.Cells(room.shape).Length == 1 && Directions.All(room.HasDoor));
        if (!single) return false;

        Begin();
        var ends = Directions.Select(_ => data.Start).ToArray();
        for (int i = 0; i < Mathf.Max(4, settings.minimumRoomCount - 1); i++)
        {
            var direction = Directions[i % 4];
            var from = ends[i % 4];
            var room = new DungeonRoom { roomData = single, position = from.position + direction };
            data.Add(room);
            DungeonData.Connect(from, from.position, direction, room);
            ends[i % 4] = room;
        }
        return true;
    }

    bool PlaceSpecialRooms()
    {
        data.MeasureDistances();
        int farthest = data.rooms.Max(room => room.distance);
        var deadEnds = Shuffle(data.DeadEnds);
        var lair = deadEnds.Find(room => room.distance == farthest && boss.HasDoor(room.doors[0].direction));
        if (lair == null) return false;
        data.Replace(lair, boss);
        deadEnds.Remove(lair);

        foreach (var room in deadEnds)
        {
            var side = room.doors[0].direction;
            if (random.NextDouble() < settings.itemRoomChance && item.HasDoor(side)) data.Replace(room, item);
            else if (random.NextDouble() < settings.shopChance && shop.HasDoor(side)) data.Replace(room, shop);
        }
        return true;
    }

    List<T> Shuffle<T>(IEnumerable<T> source)
    {
        var list = source.ToList();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }
}

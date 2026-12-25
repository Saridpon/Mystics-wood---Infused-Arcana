using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>Owns the run: seed, current floor, and turning each floor's layout into rooms.</summary>
[DefaultExecutionOrder(-200)]
public class DungeonGeneration : MonoBehaviour
{
    [Header("Seed")]
    public int seed = 12345;
    public bool useRandomSeed = true;
    [Tooltip("Optional label that shows the current seed and floor.")]
    public TMP_Text seedText;

    [Header("Floors")]
    [Min(1)] public int numberOfFloors = 3;
    [Tooltip("One entry per floor. Floors beyond the list reuse the last entry with their own seed.")]
    public FloorSettings[] floors;

    [Header("Special Rooms (RoomID)")]
    public RoomData startRoom;
    public RoomData bossRoom;
    public RoomData itemRoom;
    public RoomData shopRoom;

    [Header("Placement")]
    [Tooltip("World distance between grid cells. SetroomTest uses 42. Below 37, corridors of neighbouring rooms collide.")]
    [Min(37f)] public float roomSpacing = 42f;
    [Tooltip("World size of one room tile. SetroomTest uses 10.2.")]
    [Min(1f)] public float tileSize = 10.2f;

    [Header("Connections")]
    public CorridorGenerator corridors;

    [Header("Scene")]
    public RoomMapManager map;
    public NavMeshSurface navigation;

    [Header("Generation")]
    public bool generateOnStart = true;
    [Min(1)] public int maxGenerationAttempts = 100;
    public bool showGizmos = true;

    readonly List<GameObject> spawned = new();

    public DungeonData Data { get; private set; }
    public int Floor { get; private set; }
    public bool IsLastFloor => Floor >= numberOfFloors - 1;

    void Start()
    {
        if (generateOnStart) GenerateDungeon();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9)) GenerateDungeon();
    }
#endif

    /// <summary>Starts a new run on the first floor. Also works while playing.</summary>
    [ContextMenu("Generate Dungeon")]
    public void GenerateDungeon()
    {
        if (useRandomSeed) seed = new System.Random().Next();
        BuildFloor(0);
    }

    public void NextFloor()
    {
        if (!IsLastFloor) BuildFloor(Floor + 1);
    }

    /// <summary>Works out a floor without building it.</summary>
    public DungeonData CreateLayout(int floor) =>
        new DungeonLayoutGenerator(floors[Mathf.Min(floor, floors.Length - 1)], startRoom, bossRoom, itemRoom, shopRoom,
            DungeonLayoutGenerator.FloorSeed(seed, floor)).Generate(maxGenerationAttempts);

    void BuildFloor(int floor)
    {
        string problem = FindSetupProblem();
        var layout = problem == null ? CreateLayout(floor) : null;
        if (layout == null)
        {
            Debug.LogError("Dungeon not generated: " + (problem ?? "no valid layout for these settings."), this);
            return;
        }

        Clear();
        Floor = floor;
        Data = layout;
        foreach (var room in layout.rooms) Spawn(room);
        corridors.LinkPortals();

        Physics.SyncTransforms();
        if (navigation) navigation.BuildNavMesh();
        MovePlayerToStart();
        if (map)
        {
            map.GenerateMap();
            map.EnterRoom(layout.Start.position);
        }
        if (seedText) seedText.text = $"Seed {seed}   Floor {floor + 1}/{numberOfFloors}";
    }

    Vector3 WorldPosition(Vector2Int cell) => new Vector3(cell.x, 0, cell.y) * roomSpacing;

    void Spawn(DungeonRoom room)
    {
        // Rooms stay at the scene root because portals and the minimap find a room by its root object.
        var instance = Instantiate(room.roomData.roomPrefab, WorldPosition(room.position), Quaternion.identity);
        instance.name = $"{room.roomType} {room.position} {room.roomData.name}";
        spawned.Add(instance);

        var trigger = instance.GetComponentInChildren<RoomTrigger>();
        trigger.footprint = room.roomData.shape;
        trigger.roomPosition = room.position;
        trigger.roomType = room.roomType;
        trigger.mapManager = map;
        corridors.BuildEdges(room, instance.transform, tileSize);
    }

    void Clear()
    {
        var old = new List<GameObject>(spawned);
        old.AddRange(FindObjectsByType<CoinCollect>(FindObjectsSortMode.None).Select(coin => coin.gameObject));
        spawned.Clear();
        corridors.Clear();
        foreach (var item in old)
        {
            if (!item) continue;
            // Destroy waits until the end of the frame; inactive objects are already out of the navmesh and minimap.
            item.SetActive(false);
            if (Application.isPlaying) Destroy(item);
            else DestroyImmediate(item);
        }
    }

    void MovePlayerToStart()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (!player || !player.TryGetComponent<Rigidbody>(out var body)) return;
        var destination = WorldPosition(Data.Start.position);
        destination.y = player.transform.position.y;
        var delta = destination - player.transform.position;
        body.linearVelocity = Vector3.zero;
        body.position = player.transform.position = destination;
        CinemachineCore.OnTargetObjectWarped(player.transform, delta);
    }

    string FindSetupProblem()
    {
        if (!corridors.IsComplete) return "a corridor, door, blocked door or floor exit prefab is missing.";
        if (floors == null || floors.Length == 0) return "there are no floor settings.";
        foreach (var special in new[] { startRoom, bossRoom, itemRoom, shopRoom })
            if (!special || !special.roomPrefab || RoomTrigger.Cells(special.shape).Length != 1)
                return "the start, boss, item and shop rooms each need a RoomID asset with a 1x1 prefab.";
        if (!DungeonLayoutGenerator.Directions.All(startRoom.HasDoor)) return "the Start Room needs doors on all four sides.";
        foreach (var floor in floors)
        {
            if (floor.normalRooms == null || floor.normalRooms.Length == 0) return "a floor has no room presets.";
            if (floor.normalRooms.Any(room => !room || !room.roomPrefab)) return "a room preset or its prefab is missing.";
        }
        return null;
    }

    void OnDrawGizmos()
    {
        if (!showGizmos || Data == null) return;
        foreach (var room in Data.rooms)
        {
            Gizmos.color = room.roomType switch
            {
                RoomType.Start => Color.green,
                RoomType.Boss => Color.red,
                RoomType.Treasure => Color.yellow,
                RoomType.Shop => Color.blue,
                _ => Color.white
            };
            foreach (var cell in room.Cells)
                Gizmos.DrawWireCube(WorldPosition(cell), new Vector3(1, 0, 1) * (roomSpacing * .9f));
            foreach (var door in room.doors)
                Gizmos.DrawLine(WorldPosition(door.cell), WorldPosition(door.cell + door.direction));
        }
    }
}

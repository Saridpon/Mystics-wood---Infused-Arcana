using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Generates many seeds and checks every floor: reachable, no overlaps, boss farthest, repeatable.</summary>
public static class DungeonCheck
{
    [MenuItem("Tools/Dungeon/Check 500 Seeds")]
    public static void Run()
    {
        var dungeon = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/RoomGeneration.prefab").GetComponent<DungeonGeneration>();
        var copy = Object.Instantiate(dungeon);
        var globalRandom = Random.state;
        int failures = 0, fallbacks = 0;
        var tally = new SortedDictionary<string, int>();
        void Count(string key) => tally[key] = tally.TryGetValue(key, out int n) ? n + 1 : 1;
        void CatchFallback(string message, string trace, LogType type) { if (type == LogType.Warning) fallbacks++; }
        Application.logMessageReceived += CatchFallback;
        try
        {
            for (int seed = 0; seed < 500; seed++)
            {
                copy.seed = seed;
                var layouts = new HashSet<string>();
                for (int floor = 0; floor < copy.numberOfFloors; floor++)
                {
                    var data = copy.CreateLayout(floor);
                    var settings = copy.floors[Mathf.Min(floor, copy.floors.Length - 1)];
                    string problem = data == null ? "no layout" : data.FindProblem();
                    if (problem == null && (data.rooms.Count < settings.minimumRoomCount || data.rooms.Count > settings.maximumRoomCount)) problem = "wrong room count";
                    if (problem == null && data.rooms.Exists(room => room.branchLength > settings.maximumBranchLength)) problem = "branch too long";
                    if (problem == null && Describe(data) != Describe(copy.CreateLayout(floor))) problem = "same seed gave another layout";
                    if (problem == null && !layouts.Add(Describe(data))) problem = "two floors share a layout";
                    if (problem != null)
                    {
                        failures++;
                        Debug.LogError($"Seed {seed}, floor {floor + 1}: {problem}");
                        continue;
                    }
                    foreach (var room in data.rooms) Count(room.roomType + " " + room.roomData.shape);
                }
            }
        }
        finally
        {
            Application.logMessageReceived -= CatchFallback;
            Object.DestroyImmediate(copy.gameObject);
        }
        if (JsonUtility.ToJson(globalRandom) != JsonUtility.ToJson(Random.state)) { failures++; Debug.LogError("UnityEngine.Random was used"); }
        Debug.Log($"DUNGEON CHECK: {failures} failures, {fallbacks} fallbacks. " + string.Join(", ", tally.Select(entry => $"{entry.Key}: {entry.Value}")));
    }

    static string Describe(DungeonData data) => string.Join("|", data.rooms.Select(room =>
        $"{room.position}{room.roomData.name}{room.roomType}" + string.Concat(room.doors.Select(door => $"{door.cell}{door.direction}"))));
}

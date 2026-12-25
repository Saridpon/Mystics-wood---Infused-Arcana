
using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public enum Shape { Standard, Wide, Tall, Square, Elbow, Pit }
    public Shape footprint;
    public Vector2 Extension => footprint switch
    {
        Shape.Wide => Vector2.right,
        Shape.Tall => Vector2.up,
        Shape.Square or Shape.Elbow => Vector2.one,
        _ => Vector2.zero
    };

    static readonly Vector2Int[] StandardCells = { new(0, 0) };
    static readonly Vector2Int[] WideCells = { new(0, 0), new(1, 0) };
    static readonly Vector2Int[] TallCells = { new(0, 0), new(0, 1) };
    static readonly Vector2Int[] SquareCells = { new(0, 0), new(1, 0), new(0, 1), new(1, 1) };
    static readonly Vector2Int[] ElbowCells = { new(0, 0), new(1, 0), new(0, 1) };

    public static Vector2Int[] Cells(Shape shape) => shape switch
    {
        Shape.Wide => WideCells,
        Shape.Tall => TallCells,
        Shape.Square => SquareCells,
        Shape.Elbow => ElbowCells,
        _ => StandardCells
    };

    /// <summary>False inside the notch of an L, where two corridors would cross.</summary>
    public static bool IsOuterEdge(Shape shape, Vector2Int cell, Vector2Int direction)
    {
        foreach (var other in Cells(shape))
        {
            var step = other - cell;
            if (step.x * direction.x + step.y * direction.y > 0) return false;
        }
        return true;
    }

    [Header("Set by the dungeon generator")]
    public RoomType roomType;

    [Header("Room Coordinate")]
    public Vector2Int roomPosition;

    [Header("Map Manager")]
    public RoomMapManager mapManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.CompareTag("Player"))
        {
            if (mapManager != null)
                mapManager.EnterRoom(roomPosition);
        }
    }
}


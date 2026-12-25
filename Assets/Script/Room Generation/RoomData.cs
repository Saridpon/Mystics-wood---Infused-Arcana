using UnityEngine;

public enum RoomType
{
    Normal,
    Treasure,
    Shop,
    Boss,
    Start
}

[CreateAssetMenu(fileName = "RoomData", menuName = "Dungeon/Room Data")]
public class RoomData : ScriptableObject
{
    public GameObject roomPrefab;

    public RoomType roomType;

    public RoomTrigger.Shape shape;

    [Header("Doors")]
    public bool hasTopDoor = true;
    public bool hasBottomDoor = true;
    public bool hasLeftDoor = true;
    public bool hasRightDoor = true;

    public bool HasDoor(Vector2Int side) =>
        side == Vector2Int.up ? hasTopDoor :
        side == Vector2Int.down ? hasBottomDoor :
        side == Vector2Int.left ? hasLeftDoor : hasRightDoor;
}

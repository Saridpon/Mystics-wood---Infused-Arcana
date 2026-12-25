using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomMapManager : MonoBehaviour
{
    public RectTransform mapContent;
    public Image roomPrefab, playerMarkerPrefab, connectionPrefab;
    public float cellSpacing = 130f;
    public float roomSize = 45f;
    public float connectionThickness = 5f;
    public Color discoveredColor = Color.white;
    public Color undiscoveredColor = Color.gray;
    public Color discoveredConnectionColor = Color.white;
    public Color undiscoveredConnectionColor = Color.gray;
    [Tooltip("Tint of the room the player is in. White leaves its normal color.")]
    public Color currentRoomColor = Color.white;
    [Min(.01f)] public float mapScale = 1f;
    [Tooltip("Shrinks maps larger than this, in map units. Zero never shrinks.")]
    public Vector2 maximumSize;
    [Tooltip("Generated dungeons: big rooms cover as many grid cells as they occupy.")]
    public bool fullSizeRooms;
    public RoomStyle[] roomStyles = new RoomStyle[0];

    [System.Serializable]
    public struct RoomStyle
    {
        public RoomType type;
        public Color color;
        public Sprite icon;
    }

    class Icon
    {
        public RoomTrigger room;
        public RectTransform root;
        public List<Image> tiles = new();
        public Color color;
        public bool visited;
    }

    readonly Dictionary<Vector2Int, Icon> rooms = new();
    readonly List<(Icon a, Icon b, Image line)> links = new();
    RectTransform marker;
    Transform player;
    Icon current;
    float unit, step;
    Vector3 baseScale;

    void Awake() => baseScale = mapContent.localScale;

    void Start()
    {
        // The dungeon generator may already have drawn it.
        if (rooms.Count == 0) GenerateMap();
    }

    public void GenerateMap()
    {
        if (marker) Destroy(marker.gameObject);
        foreach (var icon in rooms.Values) Destroy(icon.root.gameObject);
        foreach (var link in links) Destroy(link.line.gameObject);
        current = null;
        rooms.Clear();
        links.Clear();

        var triggers = FindObjectsByType<RoomTrigger>(FindObjectsSortMode.None);
        if (triggers.Length == 0) return;
        unit = Mathf.Min(roomSize, cellSpacing * .45f);
        step = fullSizeRooms ? cellSpacing : unit;
        Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
        foreach (var room in triggers)
        {
            Vector2 origin = (Vector2)room.roomPosition * cellSpacing;
            min = Vector2.Min(min, origin);
            max = Vector2.Max(max, origin + room.Extension * step);
        }
        mapContent.sizeDelta = max - min + Vector2.one * (cellSpacing + unit);
        float fit = 1f;
        if (maximumSize.x > 0) fit = Mathf.Min(fit, maximumSize.x / mapContent.sizeDelta.x);
        if (maximumSize.y > 0) fit = Mathf.Min(fit, maximumSize.y / mapContent.sizeDelta.y);
        mapContent.localScale = baseScale * (mapScale * fit);

        foreach (var room in triggers)
        {
            var icon = new Icon { room = room, root = new GameObject(room.footprint.ToString(), typeof(RectTransform)).GetComponent<RectTransform>() };
            icon.root.SetParent(mapContent, false);
            icon.root.anchoredPosition = (Vector2)room.roomPosition * cellSpacing - (max + min) * .5f;
            rooms.Add(room.roomPosition, icon);
            Draw(icon);
            icon.root.gameObject.SetActive(false);
        }

        // Only actual portals reveal a neighbouring room.
        foreach (var portal in FindObjectsByType<TeleportBetweenRoom>(FindObjectsSortMode.None))
        {
            if (!portal.teleportTarget) continue;
            var source = portal.transform.root.GetComponentInChildren<RoomTrigger>();
            var target = portal.teleportTarget.root.GetComponentInChildren<RoomTrigger>();
            if (!source || !target) continue;
            var a = rooms[source.roomPosition];
            var b = rooms[target.roomPosition];
            if (links.Exists(l => (l.a == a && l.b == b) || (l.a == b && l.b == a))) continue;
            Vector2 direction, start, end;
            if (portal.direction != Vector2Int.zero)
            {
                direction = portal.direction;
                start = a.root.anchoredPosition + (Vector2)(portal.cell - source.roomPosition) * step + direction * (unit * .5f);
                end = start + direction * (cellSpacing - unit);
            }
            else
            {
                direction = ((Vector2)(target.roomPosition - source.roomPosition)).normalized;
                float reachA = Mathf.Max(0, Vector2.Dot(source.Extension, direction));
                float reachB = Mathf.Max(0, Vector2.Dot(target.Extension, -direction));
                start = a.root.anchoredPosition + direction * (reachA + .5f) * unit;
                end = b.root.anchoredPosition - direction * (reachB + .5f) * unit;
            }
            var line = Part(connectionPrefab, mapContent, (start + end) / 2,
                new Vector2(Vector2.Distance(start, end) + 1, connectionThickness));
            line.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            line.rectTransform.SetAsFirstSibling();
            line.gameObject.SetActive(false);
            links.Add((a, b, line));
        }
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        marker = Part(playerMarkerPrefab, mapContent, Vector2.zero, Vector2.one * unit * .46f).rectTransform;
        marker.gameObject.SetActive(false);
    }

    static Image Part(Image prefab, RectTransform parent, Vector2 position, Vector2 size)
    {
        var image = Instantiate(prefab, parent);
        var rect = image.rectTransform;
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        image.raycastTarget = false;
        return image;
    }

    void Draw(Icon icon)
    {
        void Tile(float x, float y, float w, float h) =>
            icon.tiles.Add(Part(roomPrefab, icon.root, new Vector2(x,y) * unit, new Vector2(w,h) * unit));

        var style = System.Array.Find(roomStyles, s => s.type == icon.room.roomType);
        bool styled = System.Array.Exists(roomStyles, s => s.type == icon.room.roomType);
        icon.color = styled ? style.color : discoveredColor;
        if (icon.room.footprint == RoomTrigger.Shape.Pit)
        {
            Tile(0, .35f, 1, .3f);
            Tile(0, -.35f, 1, .3f);
            Tile(-.35f, 0, .3f, .4f);
            Tile(.35f, 0, .3f, .4f);
            return;
        }
        if (fullSizeRooms)
        {
            float ratio = step / unit;
            Vector2 size = icon.room.Extension * ratio;
            if (icon.room.footprint == RoomTrigger.Shape.Elbow)
            {
                Tile(size.x / 2, 0, size.x + 1, 1);
                Tile(0, (size.y + 1) / 2, 1, size.y);
            }
            else
                Tile(size.x / 2, size.y / 2, size.x + 1, size.y + 1);
            if (styled && style.icon)
            {
                var symbol = Part(roomPrefab, icon.root, Vector2.zero, Vector2.one * (unit * .8f));
                symbol.sprite = style.icon;
                symbol.type = Image.Type.Simple;
                symbol.preserveAspect = true;
                symbol.color = Color.white;
            }
            return;
        }

        Vector2 extra = icon.room.Extension;
        Tile(0, 0, 1, 1);
        if (extra.x > 0) Tile(1, 0, 1, 1);
        if (extra.y > 0) Tile(0, 1, 1, 1);
        if (icon.room.footprint == RoomTrigger.Shape.Square) Tile(1, 1, 1, 1);
    }

    public void EnterRoom(Vector2Int position)
    {
        if (!rooms.TryGetValue(position, out current)) return;
        current.visited = true;
        foreach (var link in links)
        {
            if (!link.a.visited && !link.b.visited) continue;
            link.a.root.gameObject.SetActive(true);
            link.b.root.gameObject.SetActive(true);
            link.line.gameObject.SetActive(true);
            link.line.color = link.a.visited && link.b.visited ? discoveredConnectionColor : undiscoveredConnectionColor;
        }
        current.root.gameObject.SetActive(true);
        foreach (var icon in rooms.Values)
            foreach (var tile in icon.tiles)
                tile.color = !icon.visited ? undiscoveredColor
                    : icon == current && currentRoomColor != Color.white ? currentRoomColor : icon.color;
        marker.gameObject.SetActive(true);
        LateUpdate();
    }

    void LateUpdate()
    {
        if (current == null || !player) return;
        Vector3 local = current.room.transform.InverseTransformPoint(player.position) / 10.2f;
        Vector2 extra = current.room.Extension;
        var offset = new Vector2(Mathf.Clamp(local.x, -.35f, extra.x + .35f),
                                 Mathf.Clamp(local.z, -.35f, extra.y + .35f));
        // Between tile centres the marker covers a full step; past them it stays inside the tile.
        var inner = Vector2.Min(Vector2.Max(offset, Vector2.zero), extra);
        marker.anchoredPosition = current.root.anchoredPosition + inner * step + (offset - inner) * unit;
    }
}


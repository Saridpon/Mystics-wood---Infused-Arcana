
using UnityEngine;

public class MapTracker : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public RectTransform terrainMap;
    public RectTransform playerMarker;

    [Header("World Bounds")]
    public Vector2 worldMin = new Vector2(-50, -50);
    public Vector2 worldMax = new Vector2(50, 50);

    [Header("Map Settings")]
    public bool clampToMap = true;
    public bool invertX = false;
    public bool invertY = false;

    void LateUpdate()
    {
        if (player == null || terrainMap == null ||
            playerMarker == null)
            return;

        UpdatePlayerPosition();
    }

    void UpdatePlayerPosition()
    {
        // Get player position in 3D world (X, Z)
        Vector3 worldPos = player.position;

        // Convert world position to normalized map position
        float x = Mathf.InverseLerp(
            worldMin.x, worldMax.x, worldPos.x
        );

        float y = Mathf.InverseLerp(
            worldMin.y, worldMax.y, worldPos.z
        );

        if (invertX) x = 1f - x;
        if (invertY) y = 1f - y;

        // Keep marker inside map boundaries
        if (clampToMap)
        {
            x = Mathf.Clamp01(x);
            y = Mathf.Clamp01(y);
        }

        // Convert normalized position to UI position
        Vector2 mapSize = terrainMap.rect.size;
        Vector2 pivot = terrainMap.pivot;

        playerMarker.anchoredPosition = new Vector2(
            (x - pivot.x) * mapSize.x,
            (y - pivot.y) * mapSize.y
        );
    }
}

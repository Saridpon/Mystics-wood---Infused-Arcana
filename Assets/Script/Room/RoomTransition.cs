using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public sealed class RoomTransition : Graphic
{
    private static RoomTransition active;
    public static bool InProgress => active != null;
    private float aperture = 1f;

    protected override void Awake()
    {
        base.Awake();
        useLegacyMeshGeneration = false;
    }

    public static void Begin(Rigidbody player, Func<AsyncOperation> travel)
    {
        if (InProgress) return;

        player.linearVelocity = Vector3.zero;
        var root = new GameObject("Room transition", typeof(RectTransform), typeof(Canvas));
        root.layer = 5;
        DontDestroyOnLoad(root);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var panel = new GameObject("Iris", typeof(RectTransform), typeof(CanvasRenderer));
        panel.layer = root.layer;
        panel.transform.SetParent(root.transform, false);
        var iris = panel.AddComponent<RoomTransition>();
        iris.rectTransform.anchorMin = Vector2.zero;
        iris.rectTransform.anchorMax = Vector2.one;
        iris.rectTransform.offsetMin = iris.rectTransform.offsetMax = Vector2.zero;
        iris.raycastTarget = false;
        active = iris;
        iris.StartCoroutine(iris.Cross(travel));
    }

    private IEnumerator Cross(Func<AsyncOperation> travel)
    {
        yield return Animate(0f, .18f);
        // Render a fully covered frame before changing the player or scene.
        yield return null;
        var loading = travel();
        if (loading != null) yield return loading;
        yield return new WaitForSecondsRealtime(.07f);
        yield return Animate(1f, .22f);
        Destroy(transform.parent.gameObject);
    }

    private IEnumerator Animate(float end, float duration)
    {
        float start = aperture;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            aperture = Mathf.SmoothStep(start, end, elapsed / duration);
            SetVerticesDirty();
            yield return null;
        }
        aperture = end;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        var rect = rectTransform.rect;
        float outer = rect.size.magnitude * .51f;
        float radius = outer * aperture;
        float rim = Mathf.Min(radius * .2f, rect.height * .005f);
        Color32 ink = new Color32(13, 9, 23, 255);
        Color32 gold = new Color32(244, 188, 84, 255);
        if (radius <= 0f)
        {
            mesh.AddVert(rect.min, ink, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMax), ink, Vector2.zero);
            mesh.AddVert(rect.max, ink, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMin), ink, Vector2.zero);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(0, 2, 3);
            return;
        }

        const int segments = 96;
        for (int i = 0; i < segments; i++)
        {
            float a = i * (2f * Mathf.PI / segments);
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            mesh.AddVert(rect.center + dir * radius, gold, Vector2.zero);
            mesh.AddVert(rect.center + dir * (radius + rim), gold, Vector2.zero);
            mesh.AddVert(rect.center + dir * (radius + rim), ink, Vector2.zero);
            mesh.AddVert(rect.center + dir * (outer + rim), ink, Vector2.zero);
        }
        for (int i = 0; i < segments * 4; i += 2)
        {
            int next = (i + 4) % (segments * 4);
            mesh.AddTriangle(i, next, next + 1);
            mesh.AddTriangle(i, next + 1, i + 1);
        }
    }
}

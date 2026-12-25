using System.Collections.Generic;
using UnityEngine;

public class FireWall : MonoBehaviour
{
    static readonly List<FireWall> walls = new();
    static readonly Vector3 half = new(2, 1.25f, .28f);
    float damage, nextPulse;
    bool burst;
    float started;

    public static void Cast(Vector3 origin, Vector3 aim, float power, GameObject prefab)
    {
        var wall = new GameObject("Hellfire Seal").AddComponent<FireWall>();
        wall.transform.SetPositionAndRotation(origin + aim * 1.4f, Quaternion.LookRotation(aim));
        wall.damage = power * .5f;
        walls.Add(wall);
        var source = prefab.GetComponent<Renderer>();
        for (int i = 0; i < 17; i++)
        {
            var flame = Orb(wall.transform, source, i % 2 == 0 ?
                new Color(1,.16f,.01f) : new Color(1,.63f,.03f));
            flame.localPosition = new Vector3((i-8)*.23f,0,0);
        }
        Destroy(wall.gameObject, 5);
    }

    void OnDisable() => walls.Remove(this);

    public static bool Crosses(Vector3 start, Vector3 end)
    {
        var box = new Bounds(Vector3.zero, half * 2);
        foreach (var wall in walls)
        {
            var a = wall.transform.InverseTransformPoint(start);
            var b = wall.transform.InverseTransformPoint(end);
            if (box.Contains(a) || box.Contains(b) ||
                (a != b && box.IntersectRay(new Ray(a,b-a),out float d) && d <= (b-a).magnitude))
                return true;
        }
        return false;
    }

    public static void Tint(Renderer renderer, Color color)
    {
        if (!renderer) return;
        var props = new MaterialPropertyBlock();
        renderer.GetPropertyBlock(props);
        props.SetColor("_BaseColor",color);
        props.SetColor("_Color",color);
        renderer.SetPropertyBlock(props);
    }

    static Transform Orb(Transform parent, Renderer source, Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.GetComponent<Collider>().enabled = false;
        obj.transform.SetParent(parent,false);
        var mesh = obj.GetComponent<Renderer>();
        if (source) mesh.sharedMaterial = source.sharedMaterial;
        Tint(mesh,color);
        return obj.transform;
    }

    public static void Burst(Vector3 center, Renderer source, bool fire)
    {
        var ring = new GameObject("Charge burst").AddComponent<FireWall>();
        ring.burst = true;
        ring.started = Time.time;
        ring.transform.position = center;
        for (int i=0;i<20;i++)
        {
            var spark = Orb(ring.transform,source,fire ? new Color(1,.4f,0) : Color.magenta);
            spark.localPosition = Quaternion.Euler(0,i*18,0) * Vector3.forward;
            spark.localScale = Vector3.one * .11f;
        }
        Destroy(ring.gameObject,.22f);
    }

    void Update()
    {
        if (burst)
        {
            transform.localScale = Vector3.one * Mathf.Lerp(.3f,2.5f,(Time.time-started)/.2f);
            return;
        }
        for(int i=0;i<transform.childCount;i++)
        {
            float h = .95f + .34f * Mathf.Sin(Time.time*13 + i*4);
            var flame = transform.GetChild(i);
            flame.localScale = new Vector3(.35f,h,.48f);
            flame.localPosition = new Vector3(flame.localPosition.x,h*.5f-.4f,0);
        }
        if (Time.time < nextPulse) return;
        nextPulse = Time.time + .5f;
        var hit = new HashSet<EnemyHealth>();
        foreach (var c in Physics.OverlapBox(transform.position,half,transform.rotation))
        {
            var enemy = c.GetComponentInParent<EnemyHealth>();
            if (enemy && hit.Add(enemy)) enemy.takingDamage(damage);
        }
    }
}

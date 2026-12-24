using System.Collections.Generic;
using UnityEngine;

// draws the collider as an empty wire shape, used by the prototype
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ColliderOutline : MonoBehaviour
{
    public Collider source;
    public float thickness = 0.05f;

    private const int Segments = 24;

    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<int> triangles = new List<int>();
    private Mesh mesh;

    private void OnEnable() => Build();

    private void OnDestroy()
    {
        if (Application.isPlaying) Destroy(mesh);
        else DestroyImmediate(mesh);
    }

    private void Build()
    {
        if (source == null) return;
        if (mesh == null) mesh = new Mesh { name = "ColliderOutline", hideFlags = HideFlags.HideAndDontSave };

        vertices.Clear();
        triangles.Clear();
        if (source is BoxCollider box) AddBox(box.center, box.size * 0.5f);
        else if (source is CapsuleCollider capsule) AddCapsule(capsule.center, capsule.radius, capsule.height);
        else if (source is SphereCollider sphere) AddCapsule(sphere.center, sphere.radius, sphere.radius * 2f);

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    private void AddBox(Vector3 center, Vector3 half)
    {
        for (int a = -1; a <= 1; a += 2)
            for (int b = -1; b <= 1; b += 2)
            {
                AddLine(center + new Vector3(-half.x, a * half.y, b * half.z), center + new Vector3(half.x, a * half.y, b * half.z));
                AddLine(center + new Vector3(a * half.x, -half.y, b * half.z), center + new Vector3(a * half.x, half.y, b * half.z));
                AddLine(center + new Vector3(a * half.x, b * half.y, -half.z), center + new Vector3(a * half.x, b * half.y, half.z));
            }
    }

    private void AddCapsule(Vector3 center, float radius, float height)
    {
        float straight = Mathf.Max(0f, height * 0.5f - radius);
        for (int i = 0; i < Segments; i++)
        {
            float a = i * Mathf.PI * 2f / Segments;
            float b = (i + 1) * Mathf.PI * 2f / Segments;
            Vector3 flatA = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
            Vector3 flatB = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * radius;
            Vector3 up = Vector3.up * straight;
            AddLine(center + up + flatA, center + up + flatB);
            if (straight > 0f) AddLine(center - up + flatA, center - up + flatB);

            // the two halves of the side outline, moved apart by the straight part
            Vector3 shift = Mathf.Sin((a + b) * 0.5f) > 0f ? up : -up;
            AddLine(center + shift + new Vector3(flatA.x, flatA.z, 0f), center + shift + new Vector3(flatB.x, flatB.z, 0f));
            AddLine(center + shift + new Vector3(0f, flatA.z, flatA.x), center + shift + new Vector3(0f, flatB.z, flatB.x));
        }

        if (straight <= 0f) return;
        foreach (Vector3 side in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
            AddLine(center + side * radius - Vector3.up * straight, center + side * radius + Vector3.up * straight);
    }

    private void AddLine(Vector3 from, Vector3 to)
    {
        Vector3 forward = (to - from).normalized;
        Vector3 side = Vector3.Cross(forward, Mathf.Abs(forward.y) > 0.9f ? Vector3.right : Vector3.up).normalized * thickness * 0.5f;
        Vector3 up = Vector3.Cross(forward, side);
        from -= forward * thickness * 0.5f;
        to += forward * thickness * 0.5f;

        int start = vertices.Count;
        foreach (Vector3 end in new[] { from, to })
        {
            vertices.Add(end + side + up);
            vertices.Add(end - side + up);
            vertices.Add(end - side - up);
            vertices.Add(end + side - up);
        }
        for (int i = 0; i < 4; i++)
        {
            int next = (i + 1) % 4;
            triangles.AddRange(new[] { start + i, start + next, start + 4 + i, start + next, start + 4 + next, start + 4 + i });
        }
    }
}

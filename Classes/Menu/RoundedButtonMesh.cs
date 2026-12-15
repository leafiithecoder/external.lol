using System.Collections.Generic;
using UnityEngine;

namespace externallol.Classes;

// Hey template user! Don't worry too much if you don't understand this code.
// It may be quite complicated for a beginner.
// Simply put its basically doing lots of math to create rounded corners.
// I wouldn't mess with this unless you believe you're an 'advanced' developer.
public static class RoundedButtonMesh
{
    private static readonly Dictionary<(Vector3 Size, float Radius, int Segments), Mesh> MeshCache = new();

    public static void Apply(GameObject target, Vector3 size, float radius, int segments)
    {
        radius   = Mathf.Clamp(radius,   0.001f, Mathf.Min(size.y, size.z) / 2f);
        segments = Mathf.Clamp(segments, 1,      12);

        (Vector3 Size, float Radius, int Segments) key = (size, radius, segments);

        if (!MeshCache.TryGetValue(key, out Mesh mesh))
        {
            mesh = CreateMesh(size, radius, segments);
            MeshCache.Add(key, mesh);
        }

        MeshFilter meshFilter = target.GetComponent<MeshFilter>();
        meshFilter.sharedMesh = mesh;

        BoxCollider collider = target.GetComponent<BoxCollider>();

        if (collider != null)
            collider.size = size;

        target.transform.localScale = Vector3.one;
    }

    private static Mesh CreateMesh(Vector3 size, float radius, int segments)
    {
        float halfX = size.x / 2f;
        float halfY = size.y / 2f;
        float halfZ = size.z / 2f;

        // Outline of the rounded rectangle (Y/Z plane) plus the outward normal at each point.
        // Arcs include both end angles, so the straight edges between corners are exact and the
        // duplicated corner points give those edges a single, flat normal.
        List<Vector2> ring        = new();
        List<Vector2> ringNormals = new();

        AddCorner(ring, ringNormals, new Vector2( halfY - radius,  halfZ - radius), radius,   0f, segments);
        AddCorner(ring, ringNormals, new Vector2(-halfY + radius,  halfZ - radius), radius,  90f, segments);
        AddCorner(ring, ringNormals, new Vector2(-halfY + radius, -halfZ + radius), radius, 180f, segments);
        AddCorner(ring, ringNormals, new Vector2( halfY - radius, -halfZ + radius), radius, 270f, segments);

        int count = ring.Count;

        List<Vector3> vertices  = new(count * 4 + 2);
        List<Vector3> normals   = new(count * 4 + 2);
        List<Vector2> uvs       = new(count * 4 + 2);
        List<int>     triangles = new(count * 12);

        // Front face (+X).
        int frontCenter = vertices.Count;
        vertices.Add(new Vector3(halfX, 0f, 0f));
        normals.Add(Vector3.right);
        uvs.Add(new Vector2(0.5f, 0.5f));

        int frontStart = vertices.Count;

        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(halfX, ring[i].x, ring[i].y));
            normals.Add(Vector3.right);
            uvs.Add(GetUv(ring[i], size));
        }

        // Back face (-X).
        int backCenter = vertices.Count;
        vertices.Add(new Vector3(-halfX, 0f, 0f));
        normals.Add(Vector3.left);
        uvs.Add(new Vector2(0.5f, 0.5f));

        int backStart = vertices.Count;

        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(-halfX, ring[i].x, ring[i].y));
            normals.Add(Vector3.left);
            uvs.Add(GetUv(ring[i], size));
        }

        // Side wall: its own vertices so it can have outward-facing normals.
        int sideFrontStart = vertices.Count;

        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(halfX, ring[i].x, ring[i].y));
            normals.Add(new Vector3(0f, ringNormals[i].x, ringNormals[i].y));
            uvs.Add(GetUv(ring[i], size));
        }

        int sideBackStart = vertices.Count;

        for (int i = 0; i < count; i++)
        {
            vertices.Add(new Vector3(-halfX, ring[i].x, ring[i].y));
            normals.Add(new Vector3(0f, ringNormals[i].x, ringNormals[i].y));
            uvs.Add(GetUv(ring[i], size));
        }

        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;

            triangles.Add(frontCenter);
            triangles.Add(frontStart + i);
            triangles.Add(frontStart + next);

            triangles.Add(backCenter);
            triangles.Add(backStart + next);
            triangles.Add(backStart + i);

            triangles.Add(sideFrontStart + i);
            triangles.Add(sideBackStart  + i);
            triangles.Add(sideBackStart  + next);

            triangles.Add(sideFrontStart + i);
            triangles.Add(sideBackStart  + next);
            triangles.Add(sideFrontStart + next);
        }

        Mesh mesh = new()
        {
                name = $"{PluginInfo.GUID}RoundedButton_{size.y:0.###}_{size.z:0.###}",
        };

        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateBounds();

        return mesh;
    }

    private static void AddCorner(
            List<Vector2> points,
            List<Vector2> normals,
            Vector2       center,
            float         radius,
            float         startAngle,
            int           segments)
    {
        for (int i = 0; i <= segments; i++)
        {
            float progress = i / (float)segments;
            float angle    = (startAngle + progress * 90f) * Mathf.Deg2Rad;

            Vector2 direction = new(Mathf.Cos(angle), Mathf.Sin(angle));

            points.Add(center + direction * radius);
            normals.Add(direction);
        }
    }

    private static Vector2 GetUv(Vector2 point, Vector3 size) =>
            new(
                    point.x / size.y + 0.5f,
                    point.y / size.z + 0.5f);
}
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A train looping on a track around the start of the map.
/// Drop into Assets/Scripts and press Play. No other files need changing.
/// </summary>
public sealed class TileKnightTrain : MonoBehaviour
{
    const float HalfX = 8f, HalfZ = 6f, Corner = 3f;   // size of the loop, in tiles
    const float Ground = TileKnightMesh.PaintThickness;
    const float RailGap = 0.6f, CarSpacing = 1.75f;
    const int Carriages = 3;

    public float speed = 3f;                           // tiles per second

    readonly List<Transform> cars = new List<Transform>();
    readonly List<Object> made = new List<Object>();
    Material material;
    float travelled;

    static readonly Color Wood = new Color(0.36f, 0.25f, 0.18f);
    static readonly Color Steel = new Color(0.55f, 0.57f, 0.6f);
    static readonly Color Black = new Color(0.12f, 0.12f, 0.13f);
    static readonly Color Red = new Color(0.66f, 0.2f, 0.17f);
    static readonly Color Blue = new Color(0.22f, 0.36f, 0.55f);
    static readonly Color Cream = new Color(0.9f, 0.84f, 0.68f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Spawn()
    {
        if (FindObjectOfType<TileKnightTrain>() == null)
            new GameObject("TileKnight Train").AddComponent<TileKnightTrain>();
    }

    void Start()
    {
        material = new Material(Resources.Load<Shader>("TileFlat"));
        made.Add(material);
        BuildTrack();
        cars.Add(BuildEngine());
        for (int i = 0; i < Carriages; i++) cars.Add(BuildCarriage(i % 2 == 0 ? Blue : Red));
        Move();
    }

    void Update()
    {
        travelled = Mathf.Repeat(travelled + speed * Time.deltaTime, LoopLength);
        Move();
    }

    void OnDestroy()
    {
        foreach (Object o in made) Destroy(o);
    }

    void Move()
    {
        for (int i = 0; i < cars.Count; i++)
        {
            float d = travelled - i * CarSpacing;
            Vector3 front = PointAt(d + 0.5f), back = PointAt(d - 0.5f);
            cars[i].position = (front + back) * 0.5f;
            cars[i].rotation = Quaternion.LookRotation(front - back);
        }
    }

    // ---- The loop: a rectangle with rounded corners ----

    static float StraightX { get { return 2f * (HalfX - Corner); } }
    static float StraightZ { get { return 2f * (HalfZ - Corner); } }
    static float Arc { get { return Mathf.PI * 0.5f * Corner; } }
    static float LoopLength { get { return 2f * (StraightX + StraightZ) + 4f * Arc; } }

    static Vector3 PointAt(float d)
    {
        d = Mathf.Repeat(d, LoopLength);
        // One side and the corner after it, turned 90 degrees for each next side.
        for (int side = 0; side < 4; side++)
        {
            bool wide = side % 2 == 0;
            float straight = wide ? StraightX : StraightZ;
            float half = wide ? HalfX : HalfZ, across = wide ? HalfZ : HalfX;
            if (d <= straight + Arc)
            {
                Vector3 p;
                if (d <= straight) p = new Vector3(-(half - Corner) + d, 0f, -across);
                else
                {
                    float a = (d - straight) / Corner;
                    p = new Vector3(half - Corner + Mathf.Sin(a) * Corner, 0f, -across + Corner - Mathf.Cos(a) * Corner);
                }
                return Quaternion.Euler(0f, -90f * side, 0f) * p + Vector3.up * Ground;
            }
            d -= straight + Arc;
        }
        return new Vector3(-(HalfX - Corner), Ground, -HalfZ);
    }

    // ---- Models, built from coloured boxes ----

    void BuildTrack()
    {
        Transform track = Group("Track");
        int sleepers = Mathf.RoundToInt(LoopLength / 0.5f);
        for (int i = 0; i < sleepers; i++)
        {
            float d = i * LoopLength / sleepers;
            Transform s = Group("Sleeper", track);
            s.position = PointAt(d);
            s.rotation = Quaternion.LookRotation(PointAt(d + 0.1f) - PointAt(d - 0.1f));
            Box(s, new Vector3(0f, 0.03f, 0f), new Vector3(1f, 0.06f, 0.22f), Wood);
            // Rail pieces overlap a little so the corners have no gaps.
            float piece = LoopLength / sleepers + 0.06f;
            Box(s, new Vector3(-RailGap / 2f, 0.1f, 0f), new Vector3(0.08f, 0.08f, piece), Steel);
            Box(s, new Vector3(RailGap / 2f, 0.1f, 0f), new Vector3(0.08f, 0.08f, piece), Steel);
        }
    }

    Transform BuildEngine()
    {
        Transform t = Group("Engine");
        Wheels(t);
        Box(t, new Vector3(0f, 0.38f, 0f), new Vector3(0.82f, 0.14f, 1.55f), Black);
        Box(t, new Vector3(0f, 0.72f, 0.24f), new Vector3(0.6f, 0.55f, 0.95f), Red);    // boiler
        Box(t, new Vector3(0f, 0.88f, -0.48f), new Vector3(0.8f, 0.88f, 0.55f), Red);   // cab
        Box(t, new Vector3(0f, 1.36f, -0.48f), new Vector3(0.94f, 0.1f, 0.68f), Black); // roof
        Box(t, new Vector3(0f, 1.18f, 0.55f), new Vector3(0.22f, 0.4f, 0.22f), Black);  // chimney
        Box(t, new Vector3(0f, 0.72f, 0.74f), new Vector3(0.22f, 0.22f, 0.08f), Cream); // lamp
        return t;
    }

    Transform BuildCarriage(Color body)
    {
        Transform t = Group("Carriage");
        Wheels(t);
        Box(t, new Vector3(0f, 0.38f, 0f), new Vector3(0.82f, 0.14f, 1.5f), Black);
        Box(t, new Vector3(0f, 0.76f, 0f), new Vector3(0.8f, 0.64f, 1.45f), body);
        Box(t, new Vector3(0f, 0.86f, 0f), new Vector3(0.82f, 0.22f, 1.15f), Cream);    // windows
        Box(t, new Vector3(0f, 1.13f, 0f), new Vector3(0.9f, 0.1f, 1.55f), Black);      // roof
        return t;
    }

    void Wheels(Transform car)
    {
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
                Box(car, new Vector3(x * RailGap / 2f, 0.28f, z * 0.48f), new Vector3(0.14f, 0.28f, 0.3f), Black);
    }

    Transform Group(string name, Transform parent = null)
    {
        Transform t = new GameObject(name).transform;
        t.SetParent(parent != null ? parent : transform, false);
        return t;
    }

    void Box(Transform parent, Vector3 centre, Vector3 size, Color colour)
    {
        var vertices = new List<Vector3>();
        var colours = new List<Color>();
        var triangles = new List<int>();
        Vector3 h = size * 0.5f;
        for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                Vector3 n = Vector3.zero, u = Vector3.zero, v = Vector3.zero;
                n[axis] = sign * h[axis];
                int a = (axis + 1) % 3, b = (axis + 2) % 3;
                if (sign < 0) { int swap = a; a = b; b = swap; }
                u[a] = h[a];
                v[b] = h[b];
                // Fake lighting: top brightest, sides darker.
                float shade = axis == 1 ? 1f : axis == 2 ? 0.82f : 0.7f;
                Color c = colour * shade;
                c.a = 1f;
                if (QualitySettings.activeColorSpace == ColorSpace.Linear) c = c.linear;
                int start = vertices.Count;
                vertices.Add(n - u - v); vertices.Add(n + u - v); vertices.Add(n + u + v); vertices.Add(n - u + v);
                for (int i = 0; i < 4; i++) colours.Add(c);
                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }

        Mesh mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetColors(colours);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        made.Add(mesh);

        Transform box = Group("Box", parent);
        box.localPosition = centre;
        box.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        box.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
    }
}
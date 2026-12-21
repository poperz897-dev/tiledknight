using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Builds the starter floor as one native Unity mesh. The depth sampling and
/// camera values are taken from the previous TiltedKnight floor reference.
/// </summary>
[DisallowMultipleComponent]
public sealed class TileKnightWorld : MonoBehaviour
{
    [Header("Grid")]
    [Range(1, 128)] public int width = 20;
    [Range(1, 128)] public int height = 20;
    [Min(0.1f)] public float tileSize = 1f;

    [Header("Depth")]
    public bool useReferenceDepth = true;
    [Range(0, 3)] public int maxDepth = 3;
    public int seed = 7;
    [Tooltip("Top-left source coordinate of the 20x20 region sampled from the old 64x64 floor.")]
    public int referenceStartX = -32;
    public int referenceStartZ = -19;

    [Header("Raised green paint")]
    [Range(0f, 0.5f)] public float paintHeight = 0.2f;
    [Range(0.005f, 0.12f)] public float outlineWidth = 0.035f;
    public Color paintColor = new Color(190f / 255f, 214f / 255f, 120f / 255f, 1f);

    [Header("Black and white tile palette")]
    public Color tileColor = Color.black;
    public Color outlineColor = Color.white;

    private const string GeneratedFolder = "Assets/Generated";
    private const string MaterialsFolder = "Assets/Materials";
    private const string MeshPath = GeneratedFolder + "/TileKnightFloor.asset";
    private const string TileMaterialPath = MaterialsFolder + "/TileBlack.mat";
    private const string OutlineMaterialPath = MaterialsFolder + "/TileWhite.mat";
    private const string PaintMaterialPath = MaterialsFolder + "/PaintGreen.mat";

    private Mesh runtimeMesh;
    private Material[] runtimeMaterials;

    private void Start()
    {
        if (transform.Find("Generated Floor") == null)
            RebuildWorld();
    }

    /// <summary>
    /// Rebuilds the floor and stores an editable mesh/material set in the
    /// project when called from the Unity Editor.
    /// </summary>
    public void RebuildWorld()
    {
        Mesh mesh = BuildFloorMesh();
        Material[] materials;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EnsureAssetFolder(GeneratedFolder);
            EnsureAssetFolder(MaterialsFolder);
            mesh = SaveMeshAsset(mesh, MeshPath);
            materials = new[]
            {
                SaveMaterialAsset(TileMaterialPath, tileColor),
                SaveMaterialAsset(OutlineMaterialPath, outlineColor),
                SaveMaterialAsset(PaintMaterialPath, paintColor)
            };
            AssetDatabase.SaveAssets();
        }
        else
#endif
        {
            runtimeMesh = mesh;
            runtimeMaterials = new[]
            {
                CreateRuntimeMaterial(tileColor),
                CreateRuntimeMaterial(outlineColor),
                CreateRuntimeMaterial(paintColor)
            };
            materials = runtimeMaterials;
        }

        Transform oldFloor = transform.Find("Generated Floor");
        if (oldFloor != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(oldFloor.gameObject);
            else
                Destroy(oldFloor.gameObject);
#else
            Destroy(oldFloor.gameObject);
#endif
        }

        GameObject floorObject = new GameObject("Generated Floor");
        floorObject.transform.SetParent(transform, false);

        MeshFilter filter = floorObject.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;

        MeshRenderer renderer = floorObject.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = materials;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorUtility.SetDirty(this);
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
        }
#endif
    }

    private Mesh BuildFloorMesh()
    {
        MeshBuffer buffer = new MeshBuffer();
        int minX = -(width / 2);
        int minZ = -(height / 2);
        float halfWidth = width * tileSize * 0.5f;
        float halfHeight = height * tileSize * 0.5f;
        float line = Mathf.Min(outlineWidth * tileSize, tileSize * 0.2f);

        for (int zIndex = 0; zIndex < height; zIndex++)
        {
            for (int xIndex = 0; xIndex < width; xIndex++)
            {
                int gridX = minX + xIndex;
                int gridZ = minZ + zIndex;
                int depth = DepthAt(gridX, gridZ);

                float x = xIndex * tileSize - halfWidth;
                float z = zIndex * tileSize - halfHeight;
                float baseY = -depth * tileSize;
                float topY = baseY + paintHeight * tileSize;

                // The original tile top remains underneath the raised paint.
                buffer.Quad(0,
                    new Vector3(x, baseY, z),
                    new Vector3(x, baseY, z + tileSize),
                    new Vector3(x + tileSize, baseY, z + tileSize),
                    new Vector3(x + tileSize, baseY, z));

                bool positiveXExposed = DepthAtOrOutside(gridX + 1, gridZ) > depth;
                bool negativeXExposed = DepthAtOrOutside(gridX - 1, gridZ) > depth;
                bool positiveZExposed = DepthAtOrOutside(gridX, gridZ + 1) > depth;
                bool negativeZExposed = DepthAtOrOutside(gridX, gridZ - 1) > depth;

                AddRaisedPaintCap(
                    buffer, x, z, baseY, topY, tileSize, line,
                    positiveXExposed, negativeXExposed,
                    positiveZExposed, negativeZExposed);

                // The exposed sides are the same one-tile-high depth faces
                // used by the original floor. Outside the map is MAX_DEPTH+1.
                for (int side = 0; side < 4; side++)
                {
                    int neighbourX = gridX;
                    int neighbourZ = gridZ;

                    if (side == 0) neighbourX++;
                    if (side == 1) neighbourX--;
                    if (side == 2) neighbourZ++;
                    if (side == 3) neighbourZ--;

                    int neighbourDepth = DepthAtOrOutside(neighbourX, neighbourZ);
                    if (neighbourDepth <= depth)
                        continue;

                    // The original floor draws one vertical face per depth step.
                    // Keep the 1-unit segments separate so each level retains
                    // its own white edge lines instead of becoming one tall wall.
                    for (int level = depth; level < neighbourDepth; level++)
                    {
                        float wallTopY = -level * tileSize;
                        float wallBottomY = -(level + 1) * tileSize;
                        Vector3 a, b, c, d;

                        // a,b are the top edge; c,d are the bottom edge.
                        // Winding is outward-facing on each of the four sides.
                        if (side == 0) // +X
                        {
                            a = new Vector3(x + tileSize, wallTopY, z);
                            b = new Vector3(x + tileSize, wallTopY, z + tileSize);
                            c = new Vector3(x + tileSize, wallBottomY, z + tileSize);
                            d = new Vector3(x + tileSize, wallBottomY, z);
                        }
                        else if (side == 1) // -X
                        {
                            a = new Vector3(x, wallTopY, z + tileSize);
                            b = new Vector3(x, wallTopY, z);
                            c = new Vector3(x, wallBottomY, z);
                            d = new Vector3(x, wallBottomY, z + tileSize);
                        }
                        else if (side == 2) // +Z
                        {
                            a = new Vector3(x + tileSize, wallTopY, z + tileSize);
                            b = new Vector3(x, wallTopY, z + tileSize);
                            c = new Vector3(x, wallBottomY, z + tileSize);
                            d = new Vector3(x + tileSize, wallBottomY, z + tileSize);
                        }
                        else // -Z
                        {
                            a = new Vector3(x, wallTopY, z);
                            b = new Vector3(x + tileSize, wallTopY, z);
                            c = new Vector3(x + tileSize, wallBottomY, z);
                            d = new Vector3(x, wallBottomY, z);
                        }

                        buffer.Quad(0, a, b, c, d);
                        AddWallOutline(buffer, a, b, c, d, line);
                    }
                }
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "TileKnight 20x20 Floor";
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(buffer.vertices);
        mesh.subMeshCount = 3;

        for (int submesh = 0; submesh < 3; submesh++)
            mesh.SetTriangles(buffer.triangles[submesh], submesh, false);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddRaisedPaintCap(
        MeshBuffer buffer, float x, float z, float baseY, float topY,
        float size, float line,
        bool positiveXExposed, bool negativeXExposed,
        bool positiveZExposed, bool negativeZExposed)
    {
        float left = x + line;
        float right = x + size - line;
        float front = z + line;
        float back = z + size - line;

        // Four white top strips leave a clear white tile outline.
        buffer.Quad(1,
            new Vector3(x, topY, z),
            new Vector3(x, topY, z + size),
            new Vector3(x + line, topY, z + size),
            new Vector3(x + line, topY, z));

        buffer.Quad(1,
            new Vector3(x + size - line, topY, z),
            new Vector3(x + size - line, topY, z + size),
            new Vector3(x + size, topY, z + size),
            new Vector3(x + size, topY, z));

        buffer.Quad(1,
            new Vector3(left, topY, z),
            new Vector3(left, topY, z + line),
            new Vector3(right, topY, z + line),
            new Vector3(right, topY, z));

        buffer.Quad(1,
            new Vector3(left, topY, z + size - line),
            new Vector3(left, topY, z + size),
            new Vector3(right, topY, z + size),
            new Vector3(right, topY, z + size - line));

        // Only draw the raised outer side where this tile borders a lower tile.
        // Equal-height neighbours share a clean outline without coplanar faces.
        if (negativeZExposed)
            buffer.Quad(1,
                new Vector3(x, topY, z),
                new Vector3(x + size, topY, z),
                new Vector3(x + size, baseY, z),
                new Vector3(x, baseY, z));

        if (positiveZExposed)
            buffer.Quad(1,
                new Vector3(x + size, topY, z + size),
                new Vector3(x, topY, z + size),
                new Vector3(x, baseY, z + size),
                new Vector3(x + size, baseY, z + size));

        if (negativeXExposed)
            buffer.Quad(1,
                new Vector3(x, topY, z + size),
                new Vector3(x, topY, z),
                new Vector3(x, baseY, z),
                new Vector3(x, baseY, z + size));

        if (positiveXExposed)
            buffer.Quad(1,
                new Vector3(x + size, topY, z),
                new Vector3(x + size, topY, z + size),
                new Vector3(x + size, baseY, z + size),
                new Vector3(x + size, baseY, z));

        // Raised green top, inset only enough to preserve the white tile edge.
        buffer.Quad(2,
            new Vector3(left, topY + 0.001f, front),
            new Vector3(left, topY + 0.001f, back),
            new Vector3(right, topY + 0.001f, back),
            new Vector3(right, topY + 0.001f, front));

        // Green sides connect the paint surface to the original tile top:
        // the paint is a 0.2-tile raised layer, not a floating plane.
        buffer.Quad(2,
            new Vector3(left, topY, back),
            new Vector3(left, topY, front),
            new Vector3(left, baseY, front),
            new Vector3(left, baseY, back));

        buffer.Quad(2,
            new Vector3(right, topY, front),
            new Vector3(right, topY, back),
            new Vector3(right, baseY, back),
            new Vector3(right, baseY, front));

        buffer.Quad(2,
            new Vector3(left, topY, front),
            new Vector3(right, topY, front),
            new Vector3(right, baseY, front),
            new Vector3(left, baseY, front));

        buffer.Quad(2,
            new Vector3(right, topY, back),
            new Vector3(left, topY, back),
            new Vector3(left, baseY, back),
            new Vector3(right, baseY, back));
    }

    private static void AddWallOutline(
        MeshBuffer buffer, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float line)
    {
        float wallHeight = Vector3.Distance(a, d);
        float wallWidth = Vector3.Distance(a, b);
        if (wallHeight <= 0.0001f || wallWidth <= 0.0001f)
            return;

        float verticalFraction = Mathf.Clamp01(line / wallHeight);
        float horizontalFraction = Mathf.Clamp01(line / wallWidth);

        Vector3 aDown = Vector3.Lerp(a, d, verticalFraction);
        Vector3 bDown = Vector3.Lerp(b, c, verticalFraction);
        buffer.Quad(1, a, b, bDown, aDown);

        Vector3 dUp = Vector3.Lerp(d, a, verticalFraction);
        Vector3 cUp = Vector3.Lerp(c, b, verticalFraction);
        buffer.Quad(1, dUp, cUp, c, d);

        Vector3 aAcross = Vector3.Lerp(a, b, horizontalFraction);
        Vector3 dAcross = Vector3.Lerp(d, c, horizontalFraction);
        buffer.Quad(1, a, aAcross, dAcross, d);

        Vector3 bAcross = Vector3.Lerp(a, b, 1f - horizontalFraction);
        Vector3 cAcross = Vector3.Lerp(d, c, 1f - horizontalFraction);
        buffer.Quad(1, bAcross, b, c, cAcross);
    }

    private int DepthAtOrOutside(int x, int z)
    {
        int minX = -(width / 2);
        int minZ = -(height / 2);

        if (x < minX || x >= minX + width || z < minZ || z >= minZ + height)
            return maxDepth + 1;

        return DepthAt(x, z);
    }

    /// <summary>
    /// The reference floor's seeded demoDepth() pattern, cropped to 20x20.
    /// It retains the original seed, noise scale, clearing rectangle and
    /// three depth thresholds.
    /// </summary>
    private int DepthAt(int x, int z)
    {
        if (!useReferenceDepth || maxDepth == 0)
            return 0;

        // The generated grid stays centred at the origin. These coordinates
        // select which 20x20 slice of the old 64x64 depth field is sampled.
        int sourceX = referenceStartX + x + width / 2;
        int sourceZ = referenceStartZ + z + height / 2;

        if (sourceX >= -13 && sourceX < 15 && sourceZ >= -5 && sourceZ < 20)
            return 0;

        if (Mathf.Sqrt(sourceX * sourceX + sourceZ * sourceZ) < 7f)
            return 0;

        const float noiseScale = 0.07f;
        const float pitAmount = 0.5f;

        float noise =
            0.8f * ValueNoise(sourceX * noiseScale, sourceZ * noiseScale, seed) +
            0.2f * ValueNoise(
                sourceX * noiseScale * 2.3f + 17.3f,
                sourceZ * noiseScale * 2.3f - 9.1f,
                seed + 1);

        float threshold = 0.80f - 0.22f * pitAmount;

        if (noise < threshold) return 0;
        if (noise < threshold + 0.05f) return Mathf.Min(1, maxDepth);
        if (noise < threshold + 0.10f) return Mathf.Min(2, maxDepth);
        return maxDepth;
    }

    private static float ValueNoise(float x, float y, int noiseSeed)
    {
        int x0 = Mathf.FloorToInt(x);
        int y0 = Mathf.FloorToInt(y);
        float tx = x - x0;
        float ty = y - y0;

        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);

        float a = Hash(x0, y0, noiseSeed);
        float b = Hash(x0 + 1, y0, noiseSeed);
        float c = Hash(x0, y0 + 1, noiseSeed);
        float d = Hash(x0 + 1, y0 + 1, noiseSeed);

        float ab = Mathf.Lerp(a, b, tx);
        return Mathf.Lerp(ab, Mathf.Lerp(c, d, tx), ty);
    }

    private static float Hash(int x, int y, int hashSeed)
    {
        unchecked
        {
            uint h =
                (uint)x * 374761393u +
                (uint)y * 668265263u +
                (uint)hashSeed * 2246822519u;

            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (float)(h / 4294967295.0);
        }
    }

    private static Shader FlatShader()
    {
        Shader shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Standard");

        if (shader == null)
            throw new InvalidOperationException("No compatible Unity colour shader was found.");

        return shader;
    }

    private static Material CreateRuntimeMaterial(Color color)
    {
        Material material = new Material(FlatShader());
        material.color = color;
        material.hideFlags = HideFlags.DontSave;
        return material;
    }

#if UNITY_EDITOR
    private static void EnsureAssetFolder(string folder)
    {
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
    }

    private static Mesh SaveMeshAsset(Mesh generated, string path)
    {
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);

        if (existing == null)
        {
            AssetDatabase.CreateAsset(generated, path);
            return generated;
        }

        EditorUtility.CopySerialized(generated, existing);
        DestroyImmediate(generated);
        EditorUtility.SetDirty(existing);
        return existing;
    }

    private static Material SaveMaterialAsset(string path, Color color)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = FlatShader();

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }
#endif

    private sealed class MeshBuffer
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<int>[] triangles =
        {
            new List<int>(), // black tile faces
            new List<int>(), // white outlines
            new List<int>()  // raised green paint
        };

        public void Quad(int materialIndex, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
            vertices.Add(d);

            List<int> indices = triangles[materialIndex];
            indices.Add(start);
            indices.Add(start + 1);
            indices.Add(start + 2);
            indices.Add(start);
            indices.Add(start + 2);
            indices.Add(start + 3);
        }
    }
}

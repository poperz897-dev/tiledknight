using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Grass lying flat on the paint: tufts of solid, curved, pointed blades with no
/// outline, darker at the root and lighter at the tip. Placement is random but
/// repeatable; see TileKnightSettings.
/// </summary>
public static class TileKnightBlades
{
    static readonly Color32 Root = new Color32(112, 138, 74, 255);
    static readonly Color32 Tip = new Color32(128, 153, 82, 255);
    static readonly Color32 LightRoot = new Color32(150, 172, 98, 255);
    static readonly Color32 LightTip = new Color32(177, 194, 116, 255);
    static readonly Color32 ClumpRoot = new Color32(86, 113, 61, 255);
    static readonly Color32 ClumpTip = new Color32(184, 204, 114, 255);

    struct Tuft
    {
        public float x, z, size;
        public int column, row, salt, blades;
        public bool clump, light;
    }

    public static TileKnightMesh.Data Tufts()
    {
        List<Tuft> tufts = Clumps();
        Scatter(tufts, TileKnightSettings.SmallSpacing, TileKnightSettings.SmallChance, 200, false);

        // Far ones first, so nearer grass is drawn over them.
        tufts.Sort((a, b) => b.z.CompareTo(a.z));
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        foreach (Tuft tuft in tufts) Add(data, tuft);
        return data;
    }

    // Where the clumps stand; the paint is shaded under these spots.
    public static List<Vector2> ClumpPositions()
    {
        List<Vector2> positions = new List<Vector2>();
        foreach (Tuft tuft in Clumps()) positions.Add(new Vector2(tuft.x, tuft.z));
        return positions;
    }

    static List<Tuft> Clumps()
    {
        List<Tuft> tufts = new List<Tuft>();
        Scatter(tufts, TileKnightSettings.ClumpSpacing, TileKnightSettings.ClumpChance, 300, true);
        return tufts;
    }

    // Every square of ground decides for itself, from its position and the seed,
    // so a bigger map never reshuffles what was already there.
    static void Scatter(List<Tuft> tufts, float spacing, float chance, int salt, bool clump)
    {
        const float margin = 0.7f; // keeps grass from hanging over the edge
        float minX = -(TileKnightMesh.Width / 2) + margin, maxX = minX + TileKnightMesh.Width - 2 * margin;
        float minZ = -(TileKnightMesh.Length / 2) + margin, maxZ = minZ + TileKnightMesh.Length - 2 * margin;

        for (int row = Mathf.FloorToInt(minZ / spacing); row <= Mathf.FloorToInt(maxZ / spacing); row++)
        for (int column = Mathf.FloorToInt(minX / spacing); column <= Mathf.FloorToInt(maxX / spacing); column++)
        {
            float x = (column + Roll(column, row, salt, 0)) * spacing;
            float z = (row + Roll(column, row, salt, 1)) * spacing;
            if (Roll(column, row, salt, 2) > chance || x < minX || x > maxX || z < minZ || z > maxZ) continue;

            float pick = Roll(column, row, salt, 3);
            tufts.Add(new Tuft
            {
                x = x, z = z, column = column, row = row, salt = salt, clump = clump,
                light = !clump && pick < 0.25f,
                blades = clump ? 9 + (int)(Roll(column, row, salt, 4) * 4) : 3 + (int)(Roll(column, row, salt, 4) * 3),
                size = 0.8f + 0.4f * Roll(column, row, salt, 5)
            });
        }
    }

    static float Roll(int column, int row, int salt, int n)
    {
        return (float)TileKnightMesh.Hash(column, row, TileKnightSettings.Seed + salt + n);
    }

    static void Add(TileKnightMesh.Data data, Tuft tuft)
    {
        Color32 patch = TileKnightMesh.PatchColour(tuft.x, tuft.z);
        Color32 root = Tint(tuft.clump ? ClumpRoot : tuft.light ? LightRoot : Root, patch);
        Color32 tip = Tint(tuft.clump ? ClumpTip : tuft.light ? LightTip : Tip, patch);
        float length = (tuft.clump ? 1.6f : 0.6f) * tuft.size;
        float width = (tuft.clump ? 0.13f : 0.11f) * tuft.size;
        float spread = (tuft.clump ? 0.7f : 0.45f) * tuft.size;

        for (int i = 0; i < tuft.blades; i++)
        {
            // -1 is the far left blade of the fan, +1 the far right one.
            float fan = tuft.blades == 1 ? 0f : i / (float)(tuft.blades - 1) * 2f - 1f;
            float a = Roll(tuft.column, tuft.row, tuft.salt, 10 + i * 3);
            float b = Roll(tuft.column, tuft.row, tuft.salt, 11 + i * 3);
            Vector2 start = new Vector2(tuft.x + fan * spread * 0.45f, tuft.z + (a - 0.5f) * 0.12f);
            float tall = length * (1f - 0.4f * Mathf.Abs(fan)) * (0.75f + 0.5f * b);
            float lean = fan * tall * (tuft.clump ? 0.95f : 0.65f) + (a - 0.5f) * tall * 0.3f;
            // Every other clump blade is darker, so neighbours stay readable.
            bool shaded = tuft.clump && i % 2 == 1;
            Blade(data, start, lean, tall, width, root, shaded ? Color32.Lerp(root, tip, 0.45f) : tip);
        }
    }

    // One tapering blade that bends further sideways towards its tip.
    static void Blade(TileKnightMesh.Data data, Vector2 start, float lean, float tall, float width,
                      Color32 root, Color32 tip)
    {
        const int parts = 4;
        float y = TileKnightMesh.PaintThickness + 0.005f;
        for (int i = 0; i < parts; i++)
        {
            float t0 = i / (float)parts, t1 = (i + 1) / (float)parts;
            float x0 = start.x + lean * t0 * t0, x1 = start.x + lean * t1 * t1;
            float z0 = start.y + tall * t0, z1 = start.y + tall * t1;
            float w0 = width * 0.5f * (1f - t0 * t0), w1 = width * 0.5f * (1f - t1 * t1);
            data.Quad(new Vector3(x0 - w0, y, z0), new Vector3(x1 - w1, y, z1),
                      new Vector3(x1 + w1, y, z1), new Vector3(x0 + w0, y, z0), root);
            Color32 low = Color32.Lerp(root, tip, t0), high = Color32.Lerp(root, tip, t1);
            data.Recolour(low, high, high, low);
        }
    }

    static Color32 Tint(Color32 colour, Color32 patch)
    {
        Color32 middle = TileKnightSettings.Green;
        return new Color32(
            (byte)Mathf.Min(255, colour.r * patch.r / middle.r),
            (byte)Mathf.Min(255, colour.g * patch.g / middle.g),
            (byte)Mathf.Min(255, colour.b * patch.b / middle.b), 255);
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Grass lying flat on the paint, using TiltedKnight's three kinds of blade art:
/// small strokes, outlined sprigs and bushy clumps.
/// Placement is random but repeatable; see TileKnightSettings.
/// </summary>
public static class TileKnightBlades
{
    // #688344, sampled from the reference picture, and a lighter stroke for variety.
    static readonly Color32 DarkStroke = new Color32(104, 131, 68, 255);
    static readonly Color32 LightStroke = new Color32(178, 196, 132, 255);
    static readonly Color32 AsDrawn = new Color32(255, 255, 255, 255);

    // Resources/grass_blades.png: 8 x 4 cells of 80 px. 0-11 strokes, 12-22 sprigs, 23-28 clumps.
    const int Columns = 8, Cell = 80;
    const float AtlasWidth = 640f, AtlasHeight = 320f;
    static readonly int[,] Sizes = { {19,12}, {24,20}, {45,26}, {36,22}, {29,15}, {19,11}, {29,16}, {35,18}, {16,12}, {29,22}, {26,15}, {24,13}, {35,33}, {36,19}, {34,24}, {25,18}, {40,29}, {36,29}, {31,17}, {31,26}, {30,30}, {41,23}, {41,19}, {76,65}, {63,50}, {35,34}, {37,21}, {51,41}, {28,29} };

    struct Tuft
    {
        public float x, z, scale;
        public int shape;
        public bool flip;
        public Color32 colour;
    }

    public static TileKnightMesh.Data Tufts()
    {
        List<Tuft> tufts = Clumps();
        Scatter(tufts, TileKnightSettings.SmallSpacing, TileKnightSettings.SmallChance, 200, roll =>
        {
            double kind = roll(0);
            if (kind < 0.25) return (12 + (int)(roll(1) * 11) % 11, 1.4f, AsDrawn);
            return ((int)(roll(1) * 12) % 12, 1.5f, kind < 0.75 ? DarkStroke : LightStroke);
        });

        // Far ones first, so nearer grass is drawn over them.
        tufts.Sort((a, b) => b.z.CompareTo(a.z));
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        foreach (Tuft tuft in tufts)
        {
            // Tint each tuft to match the colour patch it stands on.
            Tuft tinted = tuft;
            tinted.colour = Tint(tuft.colour, TileKnightMesh.PatchColour(tuft.x, tuft.z));
            Add(data, tinted);
        }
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
        Scatter(tufts, TileKnightSettings.ClumpSpacing, TileKnightSettings.ClumpChance, 300,
                roll => (23 + (int)(roll(1) * 6) % 6, 1.1f, AsDrawn));
        return tufts;
    }

    // Every square of ground decides for itself, from its position and the seed,
    // so a bigger map never reshuffles what was already there.
    static void Scatter(List<Tuft> tufts, float spacing, float chance, int salt,
                        System.Func<System.Func<int, double>, (int, float, Color32)> pick)
    {
        const float margin = 0.7f; // keeps grass from hanging over the edge
        float minX = -(TileKnightMesh.Width / 2) + margin, maxX = minX + TileKnightMesh.Width - 2 * margin;
        float minZ = -(TileKnightMesh.Length / 2) + margin, maxZ = minZ + TileKnightMesh.Length - 2 * margin;

        for (int j = Mathf.FloorToInt(minZ / spacing); j <= Mathf.FloorToInt(maxZ / spacing); j++)
        for (int i = Mathf.FloorToInt(minX / spacing); i <= Mathf.FloorToInt(maxX / spacing); i++)
        {
            int column = i, row = j;
            System.Func<int, double> roll = n =>
                TileKnightMesh.Hash(column, row, TileKnightSettings.Seed + salt + n);

            float x = (i + (float)roll(2)) * spacing;
            float z = (j + (float)roll(3)) * spacing;
            if (roll(4) > chance || x < minX || x > maxX || z < minZ || z > maxZ) continue;

            (int shape, float scale, Color32 colour) = pick(roll);
            tufts.Add(new Tuft
            {
                x = x, z = z, shape = shape, colour = colour,
                scale = scale * (0.85f + 0.3f * (float)roll(5)),
                flip = roll(6) < 0.5
            });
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

    static void Add(TileKnightMesh.Data data, Tuft tuft)
    {
        int w = Sizes[tuft.shape, 0], h = Sizes[tuft.shape, 1];
        float halfW = w * tuft.scale / 128f, halfH = h * tuft.scale / 128f;
        float y = TileKnightMesh.PaintThickness + 0.005f;
        data.Quad(new Vector3(tuft.x - halfW, y, tuft.z - halfH), new Vector3(tuft.x - halfW, y, tuft.z + halfH),
                  new Vector3(tuft.x + halfW, y, tuft.z + halfH), new Vector3(tuft.x + halfW, y, tuft.z - halfH),
                  tuft.colour);

        float left = (tuft.shape % Columns) * Cell + 1, top = (tuft.shape / Columns) * Cell + 1;
        float u0 = left / AtlasWidth, u1 = (left + w) / AtlasWidth;
        float v0 = 1f - (top + h) / AtlasHeight, v1 = 1f - top / AtlasHeight;
        if (tuft.flip) { float swap = u0; u0 = u1; u1 = swap; }
        int first = data.Uvs.Count - 4;
        data.Uvs[first] = new Vector2(u0, v0);
        data.Uvs[first + 1] = new Vector2(u0, v1);
        data.Uvs[first + 2] = new Vector2(u1, v1);
        data.Uvs[first + 3] = new Vector2(u1, v0);
    }
}

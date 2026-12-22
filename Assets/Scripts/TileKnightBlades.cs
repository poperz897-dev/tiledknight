using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Grass lying flat on the paint, using TiltedKnight's three kinds of blade art:
/// small strokes, outlined sprigs and bushy clumps.
/// Placement is a temporary even scatter; change Tufts() when the plan is decided.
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
        System.Random random = new System.Random(7); // same layout every run
        List<Tuft> tufts = new List<Tuft>();

        // Tile width of one sprite pixel is scale / 64.
        Scatter(tufts, random, 1.6f, 0.75f, () =>
        {
            double kind = random.NextDouble();
            if (kind < 0.25) return (12 + random.Next(11), 1.4f, AsDrawn);
            return (random.Next(12), 1.5f, kind < 0.75 ? DarkStroke : LightStroke);
        });
        Scatter(tufts, random, 3.3f, 0.75f, () => (23 + random.Next(6), 1.1f, AsDrawn));

        // Far ones first, so nearer grass is drawn over them.
        tufts.Sort((a, b) => b.z.CompareTo(a.z));
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        foreach (Tuft tuft in tufts) Add(data, tuft);
        return data;
    }

    static void Scatter(List<Tuft> tufts, System.Random random, float spacing, float chance,
                        System.Func<(int, float, Color32)> pick)
    {
        const float margin = 0.7f; // keeps grass from hanging over the edge
        float width = TileKnightMesh.Width - 2 * margin, length = TileKnightMesh.Length - 2 * margin;
        int across = Mathf.RoundToInt(width / spacing), along = Mathf.RoundToInt(length / spacing);

        for (int j = 0; j < along; j++)
        for (int i = 0; i < across; i++)
        {
            float x = -width / 2f + (i + (float)random.NextDouble()) * width / across;
            float z = -length / 2f + (j + (float)random.NextDouble()) * length / along;
            if (random.NextDouble() > chance) continue;
            (int shape, float scale, Color32 colour) = pick();
            tufts.Add(new Tuft
            {
                x = x, z = z, shape = shape, colour = colour,
                scale = scale * (0.85f + 0.3f * (float)random.NextDouble()),
                flip = random.Next(2) == 0
            });
        }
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

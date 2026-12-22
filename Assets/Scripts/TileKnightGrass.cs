using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scatters the grass sprites flat on the paint. No two sprites can overlap:
/// each one reserves its whole rectangle (plus a gap) on a grid before it is
/// accepted. Amount is capped by MaxGrass and MaxGrassCover.
/// </summary>
public static class TileKnightGrass
{
    const float Cell = 0.1f;   // grid square, in tiles
    const float Edge = 0.2f;   // keeps sprites off the rim

    public struct Spot
    {
        public int sprite;
        public float x, z, width, depth; // bottom-left corner and size, in tiles
        public bool mirrored;
    }

    public static List<Spot> Plan()
    {
        List<Spot> spots = new List<Spot>();
        float left = -(TileKnightMesh.Width / 2) + Edge, near = -(TileKnightMesh.Length / 2) + Edge;
        float spanX = TileKnightMesh.Width - 2 * Edge, spanZ = TileKnightMesh.Length - 2 * Edge;
        bool[,] taken = new bool[Mathf.CeilToInt(spanX / Cell) + 1, Mathf.CeilToInt(spanZ / Cell) + 1];
        float room = spanX * spanZ * TileKnightSettings.MaxGrassCover, used = 0f;
        System.Random random = new System.Random(TileKnightSettings.Seed);

        // Small sprites are picked far more often than big clumps.
        TileKnightGrassSprites.Sprite[] all = TileKnightGrassSprites.All;
        float[] upTo = new float[all.Length];
        float total = 0f;
        for (int i = 0; i < all.Length; i++)
        {
            float tiles = all[i].width / (float)all[i].pixelsPerTile;
            total += 1f / (0.3f + tiles * tiles);
            upTo[i] = total;
        }

        // A fixed number of tries, so this always finishes.
        for (int attempt = 0; attempt < TileKnightSettings.MaxGrass * 6; attempt++)
        {
            if (spots.Count >= TileKnightSettings.MaxGrass) break;

            float pick = (float)random.NextDouble() * total;
            int index = 0;
            while (index < all.Length - 1 && upTo[index] < pick) index++;

            float width = all[index].width / (float)all[index].pixelsPerTile;
            float depth = all[index].height / (float)all[index].pixelsPerTile;
            float x = (float)random.NextDouble() * (spanX - width);
            float z = (float)random.NextDouble() * (spanZ - depth);
            bool mirrored = random.Next(2) == 0;
            if (used + width * depth > room) continue;

            float gap = TileKnightSettings.GrassGap;
            int x0 = Mathf.Max(0, Mathf.FloorToInt((x - gap) / Cell));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((z - gap) / Cell));
            int x1 = Mathf.Min(taken.GetLength(0) - 1, Mathf.FloorToInt((x + width) / Cell));
            int z1 = Mathf.Min(taken.GetLength(1) - 1, Mathf.FloorToInt((z + depth) / Cell));
            // The gap is checked on the near side and reserved on the far side.
            int gx1 = Mathf.Min(taken.GetLength(0) - 1, Mathf.FloorToInt((x + width + gap) / Cell));
            int gz1 = Mathf.Min(taken.GetLength(1) - 1, Mathf.FloorToInt((z + depth + gap) / Cell));
            if (!Free(taken, x0, z0, gx1, gz1)) continue;

            for (int i = Mathf.FloorToInt(x / Cell); i <= x1; i++)
            for (int j = Mathf.FloorToInt(z / Cell); j <= z1; j++)
                taken[i, j] = true;

            used += width * depth;
            spots.Add(new Spot { sprite = index, x = left + x, z = near + z, width = width, depth = depth, mirrored = mirrored });
        }
        return spots;
    }

    static bool Free(bool[,] taken, int x0, int z0, int x1, int z1)
    {
        for (int i = x0; i <= x1; i++)
        for (int j = z0; j <= z1; j++)
            if (taken[i, j]) return false;
        return true;
    }

    public static TileKnightMesh.Data Mesh()
    {
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        float y = TileKnightMesh.PaintThickness + 0.005f;
        foreach (Spot spot in Plan())
        {
            TileKnightGrassSprites.Sprite s = TileKnightGrassSprites.All[spot.sprite];
            float x1 = spot.x + spot.width, z1 = spot.z + spot.depth;
            data.Quad(new Vector3(spot.x, y, spot.z), new Vector3(spot.x, y, z1),
                      new Vector3(x1, y, z1), new Vector3(x1, y, spot.z), Color.white);

            float u0 = s.x / (float)TileKnightGrassSprites.AtlasWidth;
            float u1 = (s.x + s.width) / (float)TileKnightGrassSprites.AtlasWidth;
            float v0 = s.y / (float)TileKnightGrassSprites.AtlasHeight;
            float v1 = (s.y + s.height) / (float)TileKnightGrassSprites.AtlasHeight;
            if (spot.mirrored) { float swap = u0; u0 = u1; u1 = swap; }
            int start = data.Uvs.Count - 4;
            data.Uvs[start] = new Vector2(u0, v0); data.Uvs[start + 1] = new Vector2(u0, v1);
            data.Uvs[start + 2] = new Vector2(u1, v1); data.Uvs[start + 3] = new Vector2(u1, v0);
        }
        return data;
    }
}

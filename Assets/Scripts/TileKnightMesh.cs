using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Geometry only. One tile = 1 x 1 x 1 units, the same as TiltedKnight.
/// Two tile layers (y = 0 down to y = -2) with a 0.1 thick paint layer on top
/// (y = 0 up to y = 0.1). No outlines and no gaps between tiles.
/// </summary>
public static class TileKnightMesh
{
    public const int Width = TileKnightSettings.Width;
    public const int Length = TileKnightSettings.Length;
    public const int Layers = 2;
    public const float TileSize = 1f;
    public const float PaintThickness = 0.1f;

    // TiltedKnight's tile atlas (greyscale copy): 8 x 8 cells of 128 px, 4 px gutter.
    const int AtlasCells = 8, CellPx = 128, Gutter = 4, ArtPx = 120;
    const int Seed = TileKnightSettings.Seed;
    static readonly int[] Plain = { 16, 17, 20, 5, 22, 24, 25, 10 };
    static readonly int[] Mossy = { 0, 1, 3, 4, 6, 7, 8, 9, 11, 12, 14, 15 };
    static readonly int[] Cracked = { 2, 19, 23, 27, 28, 13, 30, 31 };
    const int RubbleFirst = 32, RimA = 36, RimB = 37;
    // Second layer is a little darker (brightness of TiltedKnight's depth tint).
    static readonly float[] LayerShade = { 1f, 0.88f };
    // TiltedKnight's wall shading, in the order east, west, north, south.
    static readonly float[] WallShade = { 0.84f, 0.84f, 0.78f, 1f };
    const float PaintSideShade = 0.78f;

    // Colour points per tile side; more gives smoother colour patches.
    const int PaintSteps = 2;

    public sealed class Data
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Color32> Colors = new List<Color32>();
        public readonly List<int> Triangles = new List<int>();
        public readonly List<Vector2> Uvs = new List<Vector2>();

        // Gives the last quad its own colour at each corner.
        public void Recolour(Color32 a, Color32 b, Color32 c, Color32 d)
        {
            int start = Colors.Count - 4;
            Colors[start] = a; Colors[start + 1] = b; Colors[start + 2] = c; Colors[start + 3] = d;
        }

        // Gives the last quad its own texture position at each corner.
        public void SetUv(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            int start = Uvs.Count - 4;
            Uvs[start] = a; Uvs[start + 1] = b; Uvs[start + 2] = c; Uvs[start + 3] = d;
        }

        // Corners are given clockwise as seen from outside the block.
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 colour, int cell = -1, float bottomShade = 1f)
        {
            // cell -1 means plain colour (the paint).
            if (cell < 0) for (int i = 0; i < 4; i++) Uvs.Add(Vector2.zero);
            else
            {
                Uvs.Add(AtlasUv(cell, 0, 0)); Uvs.Add(AtlasUv(cell, 0, 1));
                Uvs.Add(AtlasUv(cell, 1, 1)); Uvs.Add(AtlasUv(cell, 1, 0));
            }
            int start = Vertices.Count;
            Vertices.Add(a); Vertices.Add(b); Vertices.Add(c); Vertices.Add(d);
            for (int i = 0; i < 4; i++)
                Colors.Add(i == 0 || i == 3 ? Shade(colour, bottomShade) : colour);
            Triangles.Add(start); Triangles.Add(start + 1); Triangles.Add(start + 2);
            Triangles.Add(start); Triangles.Add(start + 2); Triangles.Add(start + 3);
        }
    }

    public static Data Tiles()
    {
        Data data = new Data();
        for (int z = 0; z < Length; z++)
        for (int x = 0; x < Width; x++)
        {
            int gx = x - Width / 2, gz = z - Length / 2;
            Top(data, x, z, 0f, Grey(1f), FloorCell(gx, gz));
            for (int layer = 0; layer < Layers; layer++)
                Walls(data, x, z, layer);
        }
        return data;
    }

    // The walls you see around the edge: rim art on the top layer, rubble below.
    static void Walls(Data data, int x, int z, int layer)
    {
        int gx = x - Width / 2, gz = z - Length / 2;
        float x0 = gx * TileSize, x1 = x0 + TileSize;
        float z0 = gz * TileSize, z1 = z0 + TileSize;
        float top = -layer * TileSize, bottom = top - TileSize;

        for (int side = 0; side < 4; side++)
        {
            bool edge = side == 0 ? x == Width - 1 : side == 1 ? x == 0
                      : side == 2 ? z == Length - 1 : z == 0;
            if (!edge) continue;

            Vector2 left = side == 0 ? new Vector2(x1, z0) : side == 1 ? new Vector2(x0, z1)
                         : side == 2 ? new Vector2(x1, z1) : new Vector2(x0, z0);
            Vector2 right = side == 0 ? new Vector2(x1, z1) : side == 1 ? new Vector2(x0, z0)
                          : side == 2 ? new Vector2(x0, z1) : new Vector2(x1, z0);

            int cell = layer > 0
                ? RubbleFirst + (int)(Hash(gx * 31 + side, gz * 17 + layer, Seed + 24) * 4) % 4
                : (((side < 2 ? gz : gx) & 1) == 0 ? RimA : RimB);

            // Order: bottom-left, top-left, top-right, bottom-right (matches the texture).
            data.Quad(new Vector3(left.x, bottom, left.y), new Vector3(left.x, top, left.y),
                      new Vector3(right.x, top, right.y), new Vector3(right.x, bottom, right.y),
                      Grey(LayerShade[layer] * WallShade[side]), cell, 0.8f);
        }
    }

    static int FloorCell(int x, int z)
    {
        double t = Math.Max(0.0, Math.Min(1.0, (ValueNoise(x * 0.11, z * 0.11, Seed + 30) - 0.45) / 0.25));
        double moss = 0.04 + 0.56 * t * t * (3 - 2 * t);
        int[] set = Hash(x, z, Seed + 21) < moss ? Mossy
                  : Hash(x, z, Seed + 22) < 0.16 ? Cracked : Plain;
        return set[(int)(Hash(x, z, Seed + 23) * set.Length) % set.Length];
    }

    public static double ValueNoise(double x, double y, int seed)
    {
        int x0 = (int)Math.Floor(x), y0 = (int)Math.Floor(y);
        double tx = x - x0, ty = y - y0;
        tx = tx * tx * (3 - 2 * tx);
        ty = ty * ty * (3 - 2 * ty);
        double a = Hash(x0, y0, seed), b = Hash(x0 + 1, y0, seed);
        double c = Hash(x0, y0 + 1, seed), d = Hash(x0 + 1, y0 + 1, seed);
        double ab = a + (b - a) * tx;
        return ab + (c + (d - c) * tx - ab) * ty;
    }

    public static double Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)seed * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return h / 4294967295.0;
        }
    }

    static Vector2 AtlasUv(int cell, float u, float v)
    {
        int column = cell % AtlasCells, row = cell / AtlasCells;
        return new Vector2(
            (column * CellPx + Gutter + u * ArtPx) / (AtlasCells * CellPx),
            ((AtlasCells - 1 - row) * CellPx + Gutter + v * ArtPx) / (AtlasCells * CellPx));
    }

    // 0 = open ground, 1 = shaded ground. Irregular patches plus the rim of the map.
    public static float Shade01(float x, float z)
    {
        double n = 0.75 * ValueNoise(x / 5.0, z / 5.0, Seed + 130) + 0.25 * ValueNoise(x / 1.8, z / 1.8, Seed + 131);
        float patch = Smooth((float)((n - 0.53) / 0.18));
        float rim = Mathf.Min(Width / 2f - Mathf.Abs(x), Length / 2f - Mathf.Abs(z));
        return Mathf.Max(patch, Smooth((3f - rim) / 3f));
    }

    static float Smooth(float t)
    {
        t = Mathf.Clamp(t, 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    // The painted floor texture carries all the colour, so the mesh itself is white.
    public static Color32 PatchColour(float x, float z)
    {
        return new Color32(255, 255, 255, 255);
    }

    // Where a point of the map falls on the painting. It repeats every FloorTiles tiles.
    static Vector2 MapUv(float x, float z)
    {
        float size = TileKnightSettings.FloorTiles;
        return new Vector2((x + Width / 2) / size, (z + Length / 2) / size);
    }

    public static Data Paint()
    {
        Data data = new Data();
        // The painting carries all the colour, so large quads are enough, even on a 400 map.
        const int chunk = 10;
        float left = -(Width / 2) * TileSize, near = -(Length / 2) * TileSize, y = PaintThickness;
        Color32 white = PatchColour(0f, 0f);
        for (int i = 0; i < Width; i += chunk)
        for (int j = 0; j < Length; j += chunk)
        {
            float x0 = left + i * TileSize, x1 = left + Mathf.Min(i + chunk, Width) * TileSize;
            float z0 = near + j * TileSize, z1 = near + Mathf.Min(j + chunk, Length) * TileSize;
            data.Quad(new Vector3(x0, y, z0), new Vector3(x0, y, z1),
                      new Vector3(x1, y, z1), new Vector3(x1, y, z0), Color.white);
            data.SetUv(MapUv(x0, z0), MapUv(x0, z1), MapUv(x1, z1), MapUv(x1, z0));

            // The 0.1 thick rim around the outside.
            if (i + chunk >= Width) Rim(data, x1, z0, x1, z1, white, white);
            if (i == 0) Rim(data, x0, z1, x0, z0, white, white);
            if (j + chunk >= Length) Rim(data, x1, z1, x0, z1, white, white);
            if (j == 0) Rim(data, x0, z0, x1, z0, white, white);
        }
        return data;
    }

    static void Rim(Data data, float ax, float az, float bx, float bz, Color32 a, Color32 b)
    {
        a = Shade(a, PaintSideShade);
        b = Shade(b, PaintSideShade);
        data.Quad(new Vector3(ax, PaintThickness, az), new Vector3(bx, PaintThickness, bz),
                  new Vector3(bx, 0f, bz), new Vector3(ax, 0f, az), a);
        data.Recolour(a, b, b, a);
    }

    static void Top(Data data, int x, int z, float y, Color32 colour, int cell = -1)
    {
        float x0 = (x - Width / 2) * TileSize, x1 = x0 + TileSize;
        float z0 = (z - Length / 2) * TileSize, z1 = z0 + TileSize;
        data.Quad(new Vector3(x0, y, z0), new Vector3(x0, y, z1),
                  new Vector3(x1, y, z1), new Vector3(x1, y, z0), colour, cell);
    }

    // Only the faces on the outside of the map exist; inner faces are never visible.
    static void Sides(Data data, int x, int z, float top, float bottom, Color32 colour)
    {
        float x0 = (x - Width / 2) * TileSize, x1 = x0 + TileSize;
        float z0 = (z - Length / 2) * TileSize, z1 = z0 + TileSize;

        if (x == Width - 1) // east
            data.Quad(new Vector3(x1, top, z0), new Vector3(x1, top, z1),
                      new Vector3(x1, bottom, z1), new Vector3(x1, bottom, z0), Shade(colour, WallShade[0]));
        if (x == 0) // west
            data.Quad(new Vector3(x0, top, z1), new Vector3(x0, top, z0),
                      new Vector3(x0, bottom, z0), new Vector3(x0, bottom, z1), Shade(colour, WallShade[1]));
        if (z == Length - 1) // north
            data.Quad(new Vector3(x1, top, z1), new Vector3(x0, top, z1),
                      new Vector3(x0, bottom, z1), new Vector3(x1, bottom, z1), Shade(colour, WallShade[2]));
        if (z == 0) // south, the side facing the camera
            data.Quad(new Vector3(x0, top, z0), new Vector3(x1, top, z0),
                      new Vector3(x1, bottom, z0), new Vector3(x0, bottom, z0), Shade(colour, WallShade[3]));
    }

    static Color32 Grey(float v)
    {
        byte b = (byte)Mathf.RoundToInt(v * 255f);
        return new Color32(b, b, b, 255);
    }

    static Color32 Shade(Color32 c, float f)
    {
        return new Color32((byte)Mathf.RoundToInt(c.r * f), (byte)Mathf.RoundToInt(c.g * f),
                           (byte)Mathf.RoundToInt(c.b * f), 255);
    }
}

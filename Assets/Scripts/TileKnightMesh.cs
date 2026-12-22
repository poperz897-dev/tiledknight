using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Geometry only. One tile = 1 x 1 x 1 units, the same as TiltedKnight.
/// Two tile layers (y = 0 down to y = -2) with a 0.1 thick paint layer on top
/// (y = 0 up to y = 0.1). No outlines and no gaps between tiles.
/// </summary>
public static class TileKnightMesh
{
    public const int Width = 20;
    public const int Length = 20;
    public const int Layers = 2;
    public const float TileSize = 1f;
    public const float PaintThickness = 0.1f;

    // Uncoloured tiles: neutral greys only.
    const float TileTop = 0.80f;
    const float TileSide = 0.66f;
    // Second layer is a little darker (brightness of TiltedKnight's depth tint).
    static readonly float[] LayerShade = { 1f, 0.88f };
    // TiltedKnight's wall shading, in the order east, west, north, south.
    static readonly float[] WallShade = { 0.84f, 0.84f, 0.78f, 1f };
    const float PaintSideShade = 0.78f;

    // Picked from the supplied colour swatch: #93A868.
    public static readonly Color32 Green = new Color32(147, 168, 104, 255);

    public sealed class Data
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Color32> Colors = new List<Color32>();
        public readonly List<int> Triangles = new List<int>();

        // Corners are given clockwise as seen from outside the block.
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 colour)
        {
            int start = Vertices.Count;
            Vertices.Add(a); Vertices.Add(b); Vertices.Add(c); Vertices.Add(d);
            for (int i = 0; i < 4; i++) Colors.Add(colour);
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
            Top(data, x, z, 0f, Grey(TileTop));
            for (int layer = 0; layer < Layers; layer++)
            {
                float top = -layer * TileSize;
                Sides(data, x, z, top, top - TileSize, Grey(TileSide * LayerShade[layer]));
            }
        }
        return data;
    }

    public static Data Paint()
    {
        Data data = new Data();
        Color32 side = Shade(Green, PaintSideShade);
        for (int z = 0; z < Length; z++)
        for (int x = 0; x < Width; x++)
        {
            Top(data, x, z, PaintThickness, Green);
            Sides(data, x, z, PaintThickness, 0f, side);
        }
        return data;
    }

    static void Top(Data data, int x, int z, float y, Color32 colour)
    {
        float x0 = (x - Width / 2) * TileSize, x1 = x0 + TileSize;
        float z0 = (z - Length / 2) * TileSize, z1 = z0 + TileSize;
        data.Quad(new Vector3(x0, y, z0), new Vector3(x0, y, z1),
                  new Vector3(x1, y, z1), new Vector3(x1, y, z0), colour);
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

using UnityEngine;

/// <summary>
/// Grass tufts lying flat on the paint. Shapes are TiltedKnight's blade marks,
/// colour is sampled from the reference picture.
/// Placement is a temporary even scatter; change Tufts() when the plan is decided.
/// </summary>
public static class TileKnightBlades
{
    // #688344
    public static readonly Color32 Colour = new Color32(104, 131, 68, 255);

    // Six shapes side by side in Resources/grass_blades.png, 64 px each.
    const int Shapes = 6;
    // Tile width of one cell; a tuft fills about half of it, so roughly 1 tile.
    const float Size = 1.7f;
    const float Spacing = 2.5f; // tiles between tufts

    public static TileKnightMesh.Data Tufts()
    {
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        System.Random random = new System.Random(7); // same layout every run
        int across = (int)(TileKnightMesh.Width / Spacing);
        int along = (int)(TileKnightMesh.Length / Spacing);
        float y = TileKnightMesh.PaintThickness + 0.005f;

        for (int j = 0; j < along; j++)
        for (int i = 0; i < across; i++)
        {
            float x = -TileKnightMesh.Width / 2f + (i + 0.2f + 0.6f * (float)random.NextDouble()) * Spacing;
            float z = -TileKnightMesh.Length / 2f + (j + 0.2f + 0.6f * (float)random.NextDouble()) * Spacing;
            int shape = random.Next(Shapes);
            float half = Size * 0.5f, u0 = shape / (float)Shapes, u1 = (shape + 1) / (float)Shapes;

            data.Quad(new Vector3(x - half, y, z - half), new Vector3(x - half, y, z + half),
                      new Vector3(x + half, y, z + half), new Vector3(x + half, y, z - half), Colour);
            int first = data.Uvs.Count - 4;
            data.Uvs[first] = new Vector2(u0, 0f);
            data.Uvs[first + 1] = new Vector2(u0, 1f);
            data.Uvs[first + 2] = new Vector2(u1, 1f);
            data.Uvs[first + 3] = new Vector2(u1, 0f);
        }
        return data;
    }
}

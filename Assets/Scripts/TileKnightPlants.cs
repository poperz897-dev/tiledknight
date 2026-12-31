using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Places the floor plants. Nothing overlaps: each plant reserves its ground first.
/// Light tufts grow anywhere, dark tufts only on shaded ground, the start area stays open.
/// The one planned overlap: a clump sometimes gets a smaller neighbour tucked behind it.
/// </summary>
public static class TileKnightPlants
{
    public const int Light = 0, Medium = 1, Dark = 2, Sprig = 3, Clover = 4, Blossom = 5, Clump = 6, Shadow = 7;
    const float Cell = 0.1f;   // grid square, in tiles
    const float Edge = 0.3f;   // keeps plants off the rim
    const float CharacterTiles = 1.74f;

    // Where grass is already painted on the floor: 4 cells per tile (Resources/floor_busy.bytes).
    public static byte[] Busy;

    static bool OnPaintedGrass(Spot spot)
    {
        if (Busy == null) return false;
        int across = TileKnightSettings.FloorTiles * 4, hit = 0, total = 0;
        for (float x = spot.x; x < spot.x + spot.width; x += 0.25f)
        for (float z = spot.z; z < spot.z + Mathf.Min(spot.depth, 1.2f); z += 0.25f)
        {
            // The painting repeats, so the grid of painted grass repeats with it.
            int i = (int)((x + TileKnightMesh.Width / 2) * 4f) % across, j = (int)((z + TileKnightMesh.Length / 2) * 4f) % across;
            total++;
            if (i >= 0 && j >= 0 && i < across && j * across + i < Busy.Length) hit += Busy[j * across + i];
        }
        return hit > total * 0.2f;
    }

    public struct Spot
    {
        public int sprite;
        public float x, z, width, height, depth; // near-left corner and size, in tiles
        public bool mirrored;
        public byte tone;
    }

    static float PerHundred(int kind)
    {
        switch (kind)
        {
            case Light: return TileKnightSettings.LightTufts;
            case Medium: return TileKnightSettings.MediumTufts;
            case Dark: return TileKnightSettings.DarkTufts;
            case Sprig: return TileKnightSettings.Sprigs;
            case Clover: return TileKnightSettings.CloverGroups;
            case Blossom: return TileKnightSettings.Blossoms;
            case Clump: return TileKnightSettings.Clumps;
            default: return 0f;
        }
    }

    static List<int> OfKind(int kind)
    {
        List<int> ids = new List<int>();
        for (int i = 0; i < TileKnightPlantSprites.All.Length; i++)
            if (TileKnightPlantSprites.All[i].kind == kind) ids.Add(i);
        return ids;
    }

    static float Roll(int attempt, int salt)
    {
        return Mathf.Min(0.9999f, (float)TileKnightMesh.Hash(attempt, salt, TileKnightSettings.Seed + 200));
    }

    public static List<Spot> Plan()
    {
        List<Spot> spots = new List<Spot>();
        float w = TileKnightMesh.Width, l = TileKnightMesh.Length;
        bool[,] taken = new bool[Mathf.CeilToInt(w / Cell) + 2, Mathf.CeilToInt(l / Cell) + 2];
        // Big things first, so the small ones fill the gaps between them.
        int[] order = { Clump, Clover, Blossom, Sprig, Dark, Medium, Light };

        foreach (int kind in order)
        {
            List<int> ids = OfKind(kind);
            if (ids.Count == 0) continue;
            int want = Mathf.RoundToInt(PerHundred(kind) * w * l / 100f);
            int placed = 0;
            for (int n = 0; n < want * 14 && placed < want; n++)
            {
                int attempt = kind * 1000003 + n;
                int id = ids[(int)(Roll(attempt, 1) * ids.Count)];
                Spot spot = Make(id, 0.85f + 0.3f * Roll(attempt, 2), attempt);
                if (w - 2 * Edge <= spot.width || l - 2 * Edge <= spot.depth) continue;
                spot.x = -w / 2f + Edge + Roll(attempt, 3) * (w - 2 * Edge - spot.width);
                spot.z = -l / 2f + Edge + Roll(attempt, 4) * (l - 2 * Edge - spot.depth);

                float cx = spot.x + spot.width / 2f, cz = spot.z + Mathf.Min(spot.depth, 0.6f) / 2f;
                float shade = TileKnightMesh.Shade01(cx, cz);
                if (kind == Dark && shade < TileKnightSettings.DarkNeedsShade) continue;
                if (kind == Clump && shade < 0.2f && Roll(attempt, 6) < 0.6f) continue;
                float clear = TileKnightSettings.SpawnClear;
                if (kind != Light && cx * cx + cz * cz < clear * clear) continue;

                if (!TryReserve(taken, spot, false)) continue;

                spots.Add(spot);
                placed++;

                // Grass grows in little groups: a neighbour or two beside some tufts.
                if ((kind == Light || kind == Medium) && Roll(attempt, 11) < 0.35f)
                {
                    for (int k = 0; k < 2 && placed < want; k++)
                    {
                        Spot near = Make(ids[(int)(Roll(attempt, 12 + k) * ids.Count)], 0.7f + 0.2f * Roll(attempt, 14 + k), attempt + 700000 * (k + 1));
                        near.x = k == 0 ? spot.x - near.width - 0.22f : spot.x + spot.width + 0.22f;
                        near.z = spot.z + (Roll(attempt, 16 + k) - 0.5f) * 0.6f;
                        if (!TryReserve(taken, near, true)) continue;
                        spots.Add(near);
                        placed++;
                    }
                }

                if (kind == Clump && Roll(attempt, 7) < 0.3f)
                {
                    Spot friend = Make(ids[(int)(Roll(attempt, 8) * ids.Count)], 0.7f, attempt + 500000);
                    friend.x = spot.x + spot.width * (Roll(attempt, 9) < 0.5f ? -0.4f : 0.7f);
                    friend.z = spot.z + 0.35f;
                    if (Mathf.Abs(friend.x) < w / 2f - 2f && Mathf.Abs(friend.z) < l / 2f - 2f) spots.Add(friend);
                }
            }
        }
        return spots;
    }

    static Spot Make(int id, float size, int attempt)
    {
        TileKnightPlantSprites.Sprite s = TileKnightPlantSprites.All[id];
        Spot spot = new Spot();
        spot.sprite = id;
        if (s.kind <= Dark) size *= TileKnightSettings.TuftScale;
        spot.width = s.width / (float)s.pixelsPerTile * size;
        spot.height = s.height / (float)s.pixelsPerTile * size;
        // A standing clump only needs the ground around its foot and a little behind it.
        spot.depth = s.kind == Clump ? spot.height : spot.height * s.stretch;
        spot.mirrored = Roll(attempt, 5) < 0.5f;
        spot.tone = (byte)(240 + (int)(Roll(attempt, 10) * 15f));
        return spot;
    }

    static int Index(float tiles, int length)
    {
        return Mathf.Clamp(Mathf.FloorToInt(tiles / Cell), 0, length - 1);
    }

    // Claims the ground under a plant, or says no if something is already there.
    static bool TryReserve(bool[,] taken, Spot spot, bool checkEdge)
    {
        float w = TileKnightMesh.Width, l = TileKnightMesh.Length, gap = TileKnightSettings.PlantGap;
        // Faint light tufts may nestle a little closer to each other.
        if (TileKnightPlantSprites.All[spot.sprite].kind == Light) gap = -0.1f;
        if (checkEdge && (Mathf.Abs(spot.x + spot.width / 2f) > w / 2f - Edge - spot.width / 2f
                          || Mathf.Abs(spot.z + spot.depth / 2f) > l / 2f - Edge - spot.depth / 2f)) return false;
        int x0 = Index(spot.x - gap + w / 2f, taken.GetLength(0));
        int x1 = Index(spot.x + spot.width + gap + w / 2f, taken.GetLength(0));
        int z0 = Index(spot.z - gap + l / 2f, taken.GetLength(1));
        int z1 = Index(spot.z + spot.depth + gap + l / 2f, taken.GetLength(1));
        if (!Free(taken, x0, z0, x1, z1) || OnPaintedGrass(spot)) return false;
        for (int i = x0; i <= x1; i++)
        for (int j = z0; j <= z1; j++)
            taken[i, j] = true;
        return true;
    }

    static bool Free(bool[,] taken, int x0, int z0, int x1, int z1)
    {
        for (int i = x0; i <= x1; i++)
        for (int j = z0; j <= z1; j++)
            if (taken[i, j]) return false;
        return true;
    }

    // Everything that lies on the paint.
    public static TileKnightMesh.Data Flat(List<Spot> spots)
    {
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        float y = TileKnightMesh.PaintThickness + 0.005f;
        foreach (Spot spot in spots)
        {
            if (TileKnightPlantSprites.All[spot.sprite].kind == Clump) continue;
            Lay(data, spot, y);
        }
        return data;
    }

    // Clumps stand up and face the camera. "up" is the camera's up direction.
    public static TileKnightMesh.Data Standing(List<Spot> spots, Vector3 up)
    {
        List<Spot> clumps = spots.FindAll(s => TileKnightPlantSprites.All[s.sprite].kind == Clump);
        // Far ones first, so near ones are drawn over them.
        clumps.Sort((a, b) => b.z.CompareTo(a.z));
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        foreach (Spot spot in clumps) Stand(data, spot.x, spot.z + 0.15f, spot.width, up * spot.height);
        for (int i = 0; i < clumps.Count; i++)
        {
            Uv(data, i * 4, clumps[i].sprite, clumps[i].mirrored, clumps[i].tone);
            // The two foot corners stay put; the wind shader reads this from the alpha.
            foreach (int foot in new[] { i * 4, i * 4 + 3 })
            {
                Color32 colour = data.Colors[foot];
                colour.a = 0;
                data.Colors[foot] = colour;
            }
        }
        return data;
    }

    // The raspberry at normal character size, standing in the middle: a size check, not a player yet.
    public static TileKnightMesh.Data Character(Vector3 up)
    {
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        float width = CharacterTiles, height = CharacterTiles * 336f / 348f;
        Stand(data, -width / 2f, 0f, width, up * height);
        data.SetUv(new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0));
        return data;
    }

    public static TileKnightMesh.Data CharacterShadow()
    {
        TileKnightMesh.Data data = new TileKnightMesh.Data();
        int id = OfKind(Shadow)[0];
        Spot spot = new Spot { sprite = id, x = -0.8f, z = -0.3f, width = 1.6f, depth = 0.8f, tone = 255 };
        Lay(data, spot, TileKnightMesh.PaintThickness + 0.008f);
        return data;
    }

    static void Lay(TileKnightMesh.Data data, Spot spot, float y)
    {
        float x1 = spot.x + spot.width, z1 = spot.z + spot.depth;
        data.Quad(new Vector3(spot.x, y, spot.z), new Vector3(spot.x, y, z1),
                  new Vector3(x1, y, z1), new Vector3(x1, y, spot.z), Color.white);
        Uv(data, data.Uvs.Count - 4, spot.sprite, spot.mirrored, spot.tone);
    }

    static void Stand(TileKnightMesh.Data data, float x, float z, float width, Vector3 rise)
    {
        Vector3 left = new Vector3(x, TileKnightMesh.PaintThickness + 0.01f, z);
        Vector3 right = left + new Vector3(width, 0f, 0f);
        data.Quad(left, left + rise, right + rise, right, Color.white);
    }

    static void Uv(TileKnightMesh.Data data, int start, int id, bool mirrored, byte tone)
    {
        TileKnightPlantSprites.Sprite s = TileKnightPlantSprites.All[id];
        float u0 = s.x / (float)TileKnightPlantSprites.AtlasWidth;
        float u1 = (s.x + s.width) / (float)TileKnightPlantSprites.AtlasWidth;
        float v0 = s.y / (float)TileKnightPlantSprites.AtlasHeight;
        float v1 = (s.y + s.height) / (float)TileKnightPlantSprites.AtlasHeight;
        if (mirrored) { float swap = u0; u0 = u1; u1 = swap; }
        data.Uvs[start] = new Vector2(u0, v0); data.Uvs[start + 1] = new Vector2(u0, v1);
        data.Uvs[start + 2] = new Vector2(u1, v1); data.Uvs[start + 3] = new Vector2(u1, v0);
        Color32 colour = new Color32(tone, tone, tone, 255);
        for (int i = 0; i < 4; i++) data.Colors[start + i] = colour;
    }
}

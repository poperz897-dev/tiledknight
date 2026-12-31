using UnityEngine;

/// <summary>
/// The recipe for the map. Everything random is worked out from a position and
/// Seed, so raising Width/Length keeps the existing ground exactly as it is and
/// fills the new ground the same way. Changing other values changes the look.
/// </summary>
public static class TileKnightSettings
{
    // Map size in tiles.
    public const int Width = 100;
    public const int Length = 100;
    public const int Seed = 7;

    // The floor, grass included, is painted in Resources/floor_paint.jpg.
    public const int FloorTiles = 100;          // tiles covered by the painting; bigger maps repeat it
    public const float WindSway = 0.05f;        // how far clump tips move, in tiles; 0 = still

    // Plants, as amounts per 100 tiles. Raise or lower these to fill or empty the floor.
    public static readonly bool PlacePlants = true;
    // Extra grass sprites on top of the painted grass. 0 = none.
    public const float LightTufts = 0f;
    public const float MediumTufts = 0f;
    public const float DarkTufts = 0f;          // shaded ground only
    public const float Sprigs = 0f;
    public const float CloverGroups = 1.2f;
    public const float Blossoms = 1.2f;
    public const float Clumps = 1f;
    public const float DarkNeedsShade = 0.45f;  // 0 = anywhere, 1 = only the deepest shade
    public const float TuftScale = 1.25f;       // size of the small grass
    public const float SpawnClear = 3.5f;       // tiles kept open around the start
    public const float PlantGap = 0.1f;

    // The older grass system (TileKnightGrass). Left off: the plants above replace it.
    public const bool PlaceGrass = false;
    public const int MaxGrass = 2500;           // hard limit on sprites
    public const float MaxGrassCover = 0.18f;   // hard limit on area used (0 to 1)
    public const float GrassGap = 0.2f;         // clear tiles between sprites
}

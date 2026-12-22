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

    // Paint colour: the middle shade, and the two it drifts towards.
    public static readonly Color32 Green = new Color32(147, 168, 104, 255);       // #93A868
    public static readonly Color32 DarkGreen = new Color32(125, 150, 87, 255);
    public static readonly Color32 LightGreen = new Color32(162, 176, 98, 255);
    public const float PatchSize = 4.5f;        // tiles across one colour patch


    // Grass sprites. OFF: nothing is placed until you turn this on.
    public const bool PlaceGrass = false;
    public const int MaxGrass = 2500;           // hard limit on sprites
    public const float MaxGrassCover = 0.18f;   // hard limit on area used (0 to 1)
    public const float GrassGap = 0.2f;         // clear tiles between sprites
}

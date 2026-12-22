using UnityEngine;

/// <summary>
/// The recipe for the map. Everything random is worked out from a position and
/// Seed, so raising Width/Length keeps the existing ground exactly as it is and
/// fills the new ground the same way. Changing other values changes the look.
/// </summary>
public static class TileKnightSettings
{
    // Map size in tiles.
    public const int Width = 20;
    public const int Length = 20;
    public const int Seed = 7;

    // Paint colour: the middle shade, and the two it drifts towards.
    public static readonly Color32 Green = new Color32(147, 168, 104, 255);       // #93A868
    public static readonly Color32 DarkGreen = new Color32(125, 150, 87, 255);
    public static readonly Color32 LightGreen = new Color32(162, 176, 98, 255);
    public const float PatchSize = 4.5f;        // tiles across one colour patch

    // Soft darker spot under each clump.
    public const float ShadeRadius = 1.1f;      // tiles
    public const float ShadeStrength = 0.11f;   // 0 = none

    // Grass: one possible spot per square of this size, and the chance it is used.
    public const float SmallSpacing = 1.55f;
    public const float SmallChance = 0.75f;
    public const float ClumpSpacing = 3.25f;
    public const float ClumpChance = 0.75f;
}

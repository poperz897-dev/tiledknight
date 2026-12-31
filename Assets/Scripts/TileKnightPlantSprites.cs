/// <summary>
/// Where each sprite sits in Resources/floor_atlas.png (pixels, from the bottom left).
/// Kinds: 0 light tuft, 1 medium tuft, 2 dark tuft, 3 sprig, 4 clover, 5 blossom, 6 clump, 7 shadow.
/// </summary>
public static class TileKnightPlantSprites
{
    public const int AtlasWidth = 2048;
    public const int AtlasHeight = 1024;

    public struct Sprite
    {
        public int x, y, width, height, pixelsPerTile, kind;
        public float stretch;   // extra depth for art drawn side-on, so the tilted camera does not squash it
        public Sprite(int x, int y, int width, int height, int pixelsPerTile, float stretch, int kind)
        { this.x = x; this.y = y; this.width = width; this.height = height; this.pixelsPerTile = pixelsPerTile; this.stretch = stretch; this.kind = kind; }
    }

    public static readonly Sprite[] All =
    {
        new Sprite(491, 602, 82, 100, 64, 1.0f, 2),
        new Sprite(737, 455, 67, 56, 64, 1.0f, 2),
        new Sprite(1966, 628, 75, 74, 64, 1.0f, 0),
        new Sprite(1879, 468, 36, 43, 64, 1.0f, 0),
        new Sprite(488, 454, 41, 57, 64, 1.0f, 1),
        new Sprite(1100, 618, 122, 84, 64, 1.0f, 2),
        new Sprite(663, 605, 118, 97, 64, 1.0f, 2),
        new Sprite(263, 596, 110, 106, 64, 1.0f, 2),
        new Sprite(76, 451, 54, 60, 64, 1.0f, 2),
        new Sprite(1072, 457, 90, 54, 64, 1.0f, 0),
        new Sprite(533, 454, 64, 57, 64, 1.0f, 2),
        new Sprite(1766, 524, 73, 62, 64, 1.0f, 0),
        new Sprite(1282, 458, 68, 53, 64, 1.0f, 1),
        new Sprite(1705, 622, 74, 80, 64, 1.0f, 2),
        new Sprite(1911, 525, 70, 61, 64, 1.0f, 2),
        new Sprite(601, 454, 64, 57, 64, 1.0f, 2),
        new Sprite(1843, 524, 64, 62, 64, 1.0f, 0),
        new Sprite(275, 519, 73, 67, 64, 1.0f, 2),
        new Sprite(1166, 457, 44, 54, 64, 1.0f, 0),
        new Sprite(352, 519, 92, 67, 64, 1.0f, 2),
        new Sprite(876, 456, 63, 55, 64, 1.0f, 2),
        new Sprite(1013, 615, 83, 87, 64, 1.0f, 2),
        new Sprite(608, 520, 83, 66, 64, 1.0f, 2),
        new Sprite(1001, 521, 75, 65, 64, 1.0f, 2),
        new Sprite(1557, 460, 61, 51, 64, 1.0f, 2),
        new Sprite(1214, 457, 64, 54, 64, 1.0f, 2),
        new Sprite(1578, 523, 90, 63, 64, 1.0f, 2),
        new Sprite(448, 519, 79, 67, 64, 1.0f, 0),
        new Sprite(134, 451, 92, 60, 64, 1.0f, 0),
        new Sprite(303, 452, 56, 59, 64, 1.0f, 0),
        new Sprite(808, 455, 64, 56, 64, 1.0f, 2),
        new Sprite(1425, 459, 62, 52, 64, 1.0f, 2),
        new Sprite(101, 517, 88, 69, 64, 1.0f, 2),
        new Sprite(1226, 618, 118, 84, 64, 1.0f, 2),
        new Sprite(412, 453, 72, 58, 64, 1.0f, 0),
        new Sprite(363, 452, 45, 59, 64, 1.0f, 1),
        new Sprite(1354, 458, 67, 53, 64, 1.0f, 2),
        new Sprite(1160, 522, 77, 64, 64, 1.0f, 2),
        new Sprite(1241, 522, 59, 64, 64, 1.0f, 2),
        new Sprite(1687, 461, 65, 50, 64, 1.0f, 2),
        new Sprite(577, 602, 82, 100, 64, 1.0f, 0),
        new Sprite(1348, 618, 122, 84, 64, 1.0f, 0),
        new Sprite(377, 596, 110, 106, 64, 1.0f, 0),
        new Sprite(669, 454, 64, 57, 64, 1.0f, 0),
        new Sprite(2, 450, 70, 61, 64, 1.0f, 0),
        new Sprite(531, 519, 73, 67, 64, 1.0f, 0),
        new Sprite(943, 456, 63, 55, 64, 1.0f, 0),
        new Sprite(695, 520, 83, 66, 64, 1.0f, 0),
        new Sprite(1622, 460, 61, 51, 64, 1.0f, 0),
        new Sprite(1672, 523, 90, 63, 64, 1.0f, 0),
        new Sprite(1491, 459, 62, 52, 64, 1.0f, 0),
        new Sprite(1474, 618, 118, 84, 64, 1.0f, 0),
        new Sprite(1304, 522, 77, 64, 64, 1.0f, 0),
        new Sprite(1756, 461, 65, 50, 64, 1.0f, 0),
        new Sprite(782, 520, 69, 66, 77, 1.35f, 0),
        new Sprite(855, 520, 70, 66, 78, 1.35f, 0),
        new Sprite(193, 517, 78, 69, 98, 1.35f, 1),
        new Sprite(929, 520, 68, 66, 85, 1.35f, 1),
        new Sprite(1010, 456, 58, 55, 72, 1.35f, 1),
        new Sprite(230, 451, 69, 60, 106, 1.35f, 3),
        new Sprite(1882, 627, 80, 75, 123, 1.35f, 3),
        new Sprite(2, 515, 47, 71, 72, 1.35f, 3),
        new Sprite(53, 515, 44, 71, 68, 1.35f, 3),
        new Sprite(1825, 464, 50, 47, 111, 1.35f, 3),
        new Sprite(1080, 521, 76, 65, 169, 1.35f, 3),
        new Sprite(1385, 522, 57, 64, 127, 1.35f, 3),
        new Sprite(1783, 622, 95, 80, 53, 1.0f, 6),
        new Sprite(785, 606, 119, 96, 66, 1.0f, 6),
        new Sprite(1879, 907, 123, 115, 68, 1.0f, 6),
        new Sprite(1596, 618, 105, 84, 58, 1.0f, 6),
        new Sprite(139, 594, 120, 108, 67, 1.0f, 6),
        new Sprite(1744, 897, 131, 125, 73, 1.0f, 6),
        new Sprite(2, 590, 133, 112, 74, 1.0f, 6),
        new Sprite(908, 611, 101, 91, 56, 1.0f, 6),
        new Sprite(2, 706, 319, 316, 290, 1.3f, 4),
        new Sprite(325, 721, 302, 301, 336, 1.3f, 4),
        new Sprite(1152, 780, 217, 242, 434, 1.3f, 4),
        new Sprite(1373, 792, 206, 230, 412, 1.3f, 4),
        new Sprite(631, 761, 231, 261, 289, 1.3f, 4),
        new Sprite(866, 768, 282, 254, 313, 1.3f, 4),
        new Sprite(1583, 854, 157, 168, 349, 1.2f, 5),
        new Sprite(1446, 522, 128, 64, 64, 1.0f, 7)
    };
}

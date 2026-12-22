/// <summary>
/// Where each cropped grass sprite sits in Resources/grass_atlas.png.
/// x, y: bottom-left corner in pixels. pixelsPerTile sets the size on the map.
/// </summary>
public static class TileKnightGrassSprites
{
    public const int AtlasWidth = 2048;
    public const int AtlasHeight = 464;

    public struct Sprite
    {
        public readonly int x, y, width, height, pixelsPerTile;
        public Sprite(int x, int y, int width, int height, int pixelsPerTile)
        { this.x = x; this.y = y; this.width = width; this.height = height; this.pixelsPerTile = pixelsPerTile; }
    }

    public static readonly Sprite[] All =
    {
        new Sprite(560, 157, 37, 92, 70),
        new Sprite(1505, 166, 45, 83, 70),
        new Sprite(1933, 173, 30, 76, 70),
        new Sprite(199, 69, 58, 71, 70),
        new Sprite(397, 71, 35, 69, 70),
        new Sprite(941, 79, 26, 61, 70),
        new Sprite(1067, 81, 17, 59, 70),
        new Sprite(785, 20, 38, 39, 70),
        new Sprite(1339, 161, 51, 88, 70),
        new Sprite(975, 79, 84, 61, 70),
        new Sprite(265, 69, 48, 71, 70),
        new Sprite(1433, 84, 49, 56, 70),
        new Sprite(132, 10, 55, 49, 70),
        new Sprite(1569, 88, 19, 52, 70),
        new Sprite(1596, 88, 48, 52, 70),
        new Sprite(683, 19, 56, 40, 70),
        new Sprite(440, 75, 103, 65, 70),
        new Sprite(1251, 83, 95, 57, 70),
        new Sprite(1092, 82, 57, 58, 70),
        new Sprite(502, 12, 90, 47, 70),
        new Sprite(747, 19, 30, 40, 70),
        new Sprite(988, 29, 39, 30, 70),
        new Sprite(1115, 30, 40, 29, 70),
        new Sprite(1249, 37, 49, 22, 70),
        new Sprite(1163, 34, 50, 25, 70),
        new Sprite(321, 69, 68, 71, 70),
        new Sprite(859, 78, 74, 62, 70),
        new Sprite(1354, 83, 71, 57, 70),
        new Sprite(398, 11, 96, 48, 70),
        new Sprite(1912, 89, 86, 51, 70),
        new Sprite(1157, 82, 86, 58, 70),
        new Sprite(195, 10, 114, 49, 70),
        new Sprite(1035, 29, 72, 30, 70),
        new Sprite(1221, 35, 20, 24, 70),
        new Sprite(1815, 347, 113, 109, 70),
        new Sprite(605, 159, 108, 90, 70),
        new Sprite(1398, 164, 99, 85, 70),
        new Sprite(1558, 168, 91, 81, 70),
        new Sprite(1779, 170, 73, 79, 70),
        new Sprite(551, 75, 202, 65, 70),
        new Sprite(761, 75, 90, 65, 70),
        new Sprite(1693, 344, 114, 112, 70),
        new Sprite(137, 151, 198, 98, 70),
        new Sprite(343, 152, 209, 97, 70),
        new Sprite(721, 159, 121, 90, 70),
        new Sprite(850, 159, 148, 90, 70),
        new Sprite(1657, 168, 114, 81, 70),
        new Sprite(8, 257, 331, 199, 120),
        new Sprite(8, 148, 121, 101, 120),
        new Sprite(1173, 160, 158, 89, 120),
        new Sprite(1860, 171, 65, 78, 120),
        new Sprite(8, 8, 116, 51, 120),
        new Sprite(686, 258, 313, 198, 120),
        new Sprite(1378, 314, 177, 142, 120),
        new Sprite(1563, 336, 122, 120, 120),
        new Sprite(1936, 349, 78, 107, 120),
        new Sprite(914, 26, 66, 33, 120),
        new Sprite(8, 67, 119, 73, 120),
        new Sprite(1007, 287, 193, 169, 120),
        new Sprite(1208, 302, 162, 154, 120),
        new Sprite(135, 68, 56, 72, 120),
        new Sprite(1652, 88, 115, 52, 120),
        new Sprite(1490, 87, 71, 53, 120),
        new Sprite(317, 10, 73, 49, 120),
        new Sprite(347, 257, 331, 199, 120),
        new Sprite(1006, 159, 159, 90, 120),
        new Sprite(600, 12, 75, 47, 120),
        new Sprite(1775, 88, 129, 52, 120),
        new Sprite(831, 22, 75, 37, 120),
    };
}

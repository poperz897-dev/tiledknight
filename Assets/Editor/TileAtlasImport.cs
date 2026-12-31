using UnityEditor;
using UnityEngine;

// Import settings for the two atlases.
internal sealed class TileAtlasImport : AssetPostprocessor
{
    // Raising this number makes Unity reimport the textures by itself.
    public override uint GetVersion() { return 5; }

    private void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;
        if (assetPath == "Assets/Resources/grass_atlas.png")
        {
            // Painted art: smooth filtering, mipmaps for the far view, exact size.
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = assetPath.EndsWith(".jpg") ? 8192 : 4096;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.textureCompression = assetPath.EndsWith(".jpg") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            return;
        }
        if (assetPath == "Assets/Resources/floor_atlas.png" || assetPath == "Assets/Resources/creature_berry_brute.png"
            || assetPath == "Assets/Resources/floor_paint.jpg")
        {
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 8;
            importer.mipmapEnabled = true;
            // The painting repeats on maps bigger than it; the sprite sheets must not.
            importer.wrapMode = assetPath.EndsWith(".jpg") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.alphaIsTransparency = assetPath.EndsWith(".png");
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            return;
        }
        if (assetPath != "Assets/Resources/tile_atlas.png") return;
        // Mipmaps stop the moire pattern when the 100 x 100 map is seen from far away.
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

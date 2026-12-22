using UnityEditor;
using UnityEngine;

// Keeps the pixel art sharp: no compression, no mipmaps, no resizing.
internal sealed class TileAtlasImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        TextureImporter importer = (TextureImporter)assetImporter;
        if (assetPath == "Assets/Resources/grass_atlas.png")
        {
            // Painted art: smooth filtering, mipmaps for the far view, exact size.
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            return;
        }
        if (assetPath != "Assets/Resources/tile_atlas.png") return;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

using UnityEditor;
using UnityEngine;

// Keeps the pixel art sharp: no compression, no mipmaps, no resizing.
internal sealed class TileAtlasImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (assetPath != "Assets/Resources/tile_atlas.png") return;
        TextureImporter importer = (TextureImporter)assetImporter;
        importer.filterMode = FilterMode.Point;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

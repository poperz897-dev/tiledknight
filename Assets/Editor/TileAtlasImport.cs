using UnityEditor;
using UnityEngine;

// Import settings for the two atlases.
internal sealed class TileAtlasImport : AssetPostprocessor
{
    // Raising this number makes Unity reimport the textures by itself.
    public override uint GetVersion() { return 1; }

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
        // Mipmaps stop the moire pattern when the 100 x 100 map is seen from far away.
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 8;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

using UnityEditor;

/// <summary>确保水果 PNG 首次导入 Unity 时可直接作为 Sprite 使用。</summary>
public class FruitSpriteImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/FruitSprites/") ||
            !assetPath.EndsWith(".png"))
        {
            return;
        }

        TextureImporter importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        bool isButton = assetPath.Contains("/Buttons/");
        bool isLargeUi = assetPath.EndsWith("水果背景.png") || assetPath.EndsWith("水果数字乐园标题.png");
        importer.spritePixelsPerUnit = isButton || isLargeUi ? 100f : 256f;
        importer.spriteBorder = isButton
            ? new UnityEngine.Vector4(52f, 52f, 52f, 52f)
            : UnityEngine.Vector4.zero;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
    }
}

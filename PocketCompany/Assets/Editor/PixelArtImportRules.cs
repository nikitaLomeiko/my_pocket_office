using UnityEditor;
using UnityEngine;

namespace PocketCompany.EditorTools
{
    public sealed class PixelArtImportRules : AssetPostprocessor
    {
        private const uint RulesVersion = 4;
        private const int SpritePixelsPerUnit = 64;

        private const string UiFolder = "Assets/Resources/UI/";
        private const string AvatarFolder = "Assets/Resources/Avatars/";
        private const string WorldFolder = "Assets/Resources/World/";
        private const string PoseFolder = "Assets/Resources/Poses/";
        private const string FontFolder = "Assets/Resources/Fonts/";

        public override uint GetVersion()
        {
            return RulesVersion;
        }

        private void OnPreprocessTexture()
        {
            var importer = (TextureImporter)assetImporter;

            if (assetPath.StartsWith(UiFolder))
            {
                ApplyPixelRules(importer, TextureImporterType.Default, TextureWrapMode.Clamp);
            }
            else if (assetPath.StartsWith(AvatarFolder))
            {
                ApplyPixelRules(importer, TextureImporterType.Sprite, TextureWrapMode.Clamp);
                importer.spriteImportMode = SpriteImportMode.Single;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.spritePixelsPerUnit = SpritePixelsPerUnit;
            }
            else if (assetPath.StartsWith(PoseFolder))
            {
                ApplyPixelRules(importer, TextureImporterType.Default, TextureWrapMode.Clamp);
            }
            else if (assetPath.StartsWith(WorldFolder))
            {
                ApplyPixelRules(importer, TextureImporterType.Default, TextureWrapMode.Repeat);
            }
        }

        private void OnPreprocessAsset()
        {
            if (assetPath.StartsWith(FontFolder) && assetImporter is TrueTypeFontImporter fontImporter)
            {
                fontImporter.fontRenderingMode = FontRenderingMode.HintedRaster;
            }
        }

        private static void ApplyPixelRules(TextureImporter importer, TextureImporterType type, TextureWrapMode wrapMode)
        {
            importer.textureType = type;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = wrapMode;
        }
    }
}

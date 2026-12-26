// Pixel Combat VFX & Particle Sprite Sheets (30 Animations)
// Written to Godot 4.x & Unity 2D Sprite specs.
// Place this script inside an `Editor/` folder in your Unity project (e.g. Assets/Editor/ImportPixelVFX.cs).
// Automatically configures crisp 64x64 pixel-art Sprite Multiple slicing, FilterMode.Point, and Uncompressed quality.

#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class ImportPixelVFX : AssetPostprocessor
{
    private const int FrameWidth = 64;
    private const int FrameHeight = 64;
    private const float PixelsPerUnit = 64f;

    // Auto-configure any PNG placed under a folder containing "PixelCombatVFX" or "sprites"
    private void OnPreprocessTexture()
    {
        if (!assetPath.EndsWith(".png")) return;
        string normalized = assetPath.Replace("\\", "/");
        if (!normalized.Contains("PixelCombatVFX") && !normalized.Contains("product6_pixel_vfx"))
            return;

        ConfigureImporter((TextureImporter)assetImporter);
    }

    [MenuItem("Tools/Pixel Combat VFX/Configure Selected Sprite Sheets (64x64 Point)")]
    public static void ConfigureSelectedSheets()
    {
        int updated = 0;
        foreach (Object obj in Selection.objects)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".png")) continue;

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            ConfigureImporter(importer);

            // Read actual pixel width from PNG to slice exact 64x64 horizontal grid
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null && tex.width >= FrameWidth && tex.height == FrameHeight)
            {
                SliceHorizontal64(importer, Path.GetFileNameWithoutExtension(path), tex.width, tex.height);
            }

            importer.SaveAndReimport();
            updated++;
        }

        Debug.Log($"[PixelCombatVFX] Configured {updated} pixel sprite sheet(s) as 64x64 Multiple / FilterMode.Point / Uncompressed.");
    }

    private static void ConfigureImporter(TextureImporter importer)
    {
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
    }

    private static void SliceHorizontal64(TextureImporter importer, string baseName, int sheetWidth, int sheetHeight)
    {
        int frameCount = Mathf.Max(1, sheetWidth / FrameWidth);
        var metas = new List<SpriteMetaData>(frameCount);
        for (int i = 0; i < frameCount; i++)
        {
            metas.Add(new SpriteMetaData
            {
                name = $"{baseName}_{i:D2}",
                rect = new Rect(i * FrameWidth, 0, FrameWidth, FrameHeight),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            });
        }
#pragma warning disable CS0618
        importer.spritesheet = metas.ToArray();
#pragma warning restore CS0618
    }
}
#endif

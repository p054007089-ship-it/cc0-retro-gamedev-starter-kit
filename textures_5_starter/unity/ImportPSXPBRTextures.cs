// =============================================================================
// Seamless Procedural PSX & PBR Texture Pack (40 Materials / 400 Maps)
// Written to Unity URP Lit (Universal Render Pipeline/Lit) specs (CC0 1.0)
//
// Installation:
//   1. Place this script inside any `Assets/Editor/` folder in your Unity project.
//   2. Copy `textures/pbr_512/` and/or `textures/psx_128/` into `Assets/Textures/PSX_PBR/`.
//   3. Click menu: Tools -> PSX & PBR Textures -> Configure & Build URP Materials
//
// What it does automatically:
//   - Configures `normal.png` as TextureImporterType.NormalMap (OpenGL +Y up native!)
//   - Disables sRGB on `roughness.png`, `height.png`, and `ao.png`
//   - Applies crisp Point filtering (uncompressed) to `psx_128` and Bilinear + Aniso 8 to `pbr_512`
//   - Converts `roughness.png` -> Unity URP `_MetallicGlossMap` Smoothness alpha (1 - roughness)
//   - Generates ready-to-use URP/Lit `.mat` assets in `Assets/Materials/PSX_PBR/`
// =============================================================================

#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ImportPSXPBRTextures
{
    private const string SourceRoot = "Assets/Textures/PSX_PBR";
    private const string OutputRoot = "Assets/Materials/PSX_PBR";

    [MenuItem("Tools/PSX & PBR Textures/Configure & Build URP Materials")]
    public static void BuildAllMaterials()
    {
        if (!AssetDatabase.IsValidFolder(SourceRoot))
        {
            EditorUtility.DisplayDialog(
                "PSX & PBR Importer",
                "Folder not found: " + SourceRoot + "\nCopy textures/pbr_512 or textures/psx_128 there first.",
                "OK"
            );
            return;
        }

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        bool isUrp = litShader != null;
        if (!isUrp)
        {
            litShader = Shader.Find("Standard");
        }

        int count = 0;
        foreach (string tier in new[] { "pbr_512", "psx_128" })
        {
            string tierPath = SourceRoot + "/" + tier;
            if (!AssetDatabase.IsValidFolder(tierPath)) continue;

            bool isPsx = tier == "psx_128";
            string outTierDir = OutputRoot + "/" + tier;
            EnsureFolder(outTierDir);

            string[] subDirs = Directory.GetDirectories(tierPath);
            foreach (string fullSub in subDirs)
            {
                string matName = Path.GetFileName(fullSub);
                string relDir = tierPath + "/" + matName;

                ConfigureTexture(relDir + "/albedo.png", isNormal: false, isLinear: false, isPsx: isPsx, readable: false);
                ConfigureTexture(relDir + "/normal.png", isNormal: true, isLinear: true, isPsx: isPsx, readable: false);
                ConfigureTexture(relDir + "/roughness.png", isNormal: false, isLinear: true, isPsx: isPsx, readable: true);
                ConfigureTexture(relDir + "/height.png", isNormal: false, isLinear: true, isPsx: isPsx, readable: false);
                ConfigureTexture(relDir + "/ao.png", isNormal: false, isLinear: true, isPsx: isPsx, readable: false);

                string smoothPath = relDir + "/unity_metallic_smoothness.png";
                BuildUnitySmoothnessMap(relDir + "/roughness.png", smoothPath, isPsx);

                string matPath = outTierDir + "/" + matName + ".mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(litShader);
                    AssetDatabase.CreateAsset(mat, matPath);
                }

                Texture2D alb = AssetDatabase.LoadAssetAtPath<Texture2D>(relDir + "/albedo.png");
                Texture2D nrm = AssetDatabase.LoadAssetAtPath<Texture2D>(relDir + "/normal.png");
                Texture2D ao  = AssetDatabase.LoadAssetAtPath<Texture2D>(relDir + "/ao.png");
                Texture2D hgt = AssetDatabase.LoadAssetAtPath<Texture2D>(relDir + "/height.png");
                Texture2D sm  = AssetDatabase.LoadAssetAtPath<Texture2D>(smoothPath);

                if (isUrp)
                {
                    mat.SetTexture("_BaseMap", alb);
                    mat.SetColor("_BaseColor", Color.white);
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetFloat("_BumpScale", 1.0f);
                    mat.EnableKeyword("_NORMALMAP");

                    if (sm != null)
                    {
                        mat.SetTexture("_MetallicGlossMap", sm);
                        mat.SetFloat("_Metallic", 0.0f);
                        mat.SetFloat("_Smoothness", 1.0f);
                        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                    }

                    mat.SetTexture("_OcclusionMap", ao);
                    mat.SetFloat("_OcclusionStrength", 0.75f);

                    if (hgt != null)
                    {
                        mat.SetTexture("_ParallaxMap", hgt);
                        mat.SetFloat("_Parallax", isPsx ? 0.015f : 0.025f);
                        mat.EnableKeyword("_PARALLAXMAP");
                    }
                }
                else
                {
                    mat.SetTexture("_MainTex", alb);
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetTexture("_MetallicGlossMap", sm);
                    mat.SetTexture("_OcclusionMap", ao);
                    mat.SetTexture("_ParallaxMap", hgt);
                    mat.EnableKeyword("_NORMALMAP");
                }

                EditorUtility.SetDirty(mat);
                count++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[P7 PSX/PBR] Configured textures and built " + count + " materials in " + OutputRoot);
    }

    private static void ConfigureTexture(string assetPath, bool isNormal, bool isLinear, bool isPsx, bool readable)
    {
        TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (imp == null) return;

        imp.textureType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        imp.sRGBTexture = !isLinear;
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.filterMode = isPsx ? FilterMode.Point : FilterMode.Bilinear;
        imp.anisoLevel = isPsx ? 1 : 8;
        imp.mipmapEnabled = !isPsx;
        imp.isReadable = readable;
        imp.textureCompression = isPsx ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        imp.SaveAndReimport();
    }

    private static void BuildUnitySmoothnessMap(string roughAssetPath, string outAssetPath, bool isPsx)
    {
        Texture2D roughTex = AssetDatabase.LoadAssetAtPath<Texture2D>(roughAssetPath);
        if (roughTex == null) return;

        int w = roughTex.width;
        int h = roughTex.height;
        Color32[] src = roughTex.GetPixels32();
        Color32[] dst = new Color32[src.Length];
        for (int i = 0; i < src.Length; i++)
        {
            byte smooth = (byte)(255 - src[i].r);
            dst[i] = new Color32(0, 0, 0, smooth);
        }

        Texture2D outTex = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
        outTex.SetPixels32(dst);
        outTex.Apply();
        File.WriteAllBytes(outAssetPath, outTex.EncodeToPNG());
        Object.DestroyImmediate(outTex);

        AssetDatabase.ImportAsset(outAssetPath, ImportAssetOptions.ForceSynchronousImport);
        ConfigureTexture(outAssetPath, isNormal: false, isLinear: true, isPsx: isPsx, readable: false);
    }

    private static void EnsureFolder(string folderPath)
    {
        string[] parts = folderPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }
}
#endif

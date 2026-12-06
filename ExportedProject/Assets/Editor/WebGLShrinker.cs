// Tools > Shrink Assets For WebGL
// Adds WebGL-only import overrides so the browser build fits in memory. Editor/Windows quality is unchanged.
//  - Textures: max 512 px (1024 for Sprite/GUI/Lightmap), compressed + crunched (quality 50).
//    Textures used by standalone Sprite .asset files keep full size: those sprites store pixel rects
//    of the original texture, so downscaling the texture would break them.
//  - Audio: AAC, quality 0.4.
// Writes webgl-shrink-report.txt. Safe to run again (already-shrunk assets are skipped).
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class WebGLShrinker
{
    private const string Platform = "WebGL";

    [MenuItem("Tools/Shrink Assets For WebGL")]
    private static void Run()
    {
        string root = Path.GetDirectoryName(Application.dataPath);
        string reportPath = Path.Combine(root, "webgl-shrink-report.txt");
        int tex = 0, texSkipped = 0, audio = 0, audioSkipped = 0;
        File.WriteAllText(reportPath, "RUNNING... " + System.DateTime.Now + "\n");
        HashSet<string> spriteTextures = SpriteAssetTextureGuids();
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" }))
            {
                var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                if (ti == null) { texSkipped++; continue; }
                bool big = ti.textureType == TextureImporterType.Sprite || ti.textureType == TextureImporterType.GUI
                        || ti.textureType == TextureImporterType.Lightmap;
                int max = spriteTextures.Contains(guid) ? ti.maxTextureSize : Mathf.Min(ti.maxTextureSize, big ? 1024 : 512);
                TextureImporterPlatformSettings s = ti.GetPlatformTextureSettings(Platform);
                if (s.overridden && s.maxTextureSize == max && s.crunchedCompression) { texSkipped++; continue; }
                s.name = Platform;
                s.overridden = true;
                s.maxTextureSize = max;
                s.format = TextureImporterFormat.Automatic;
                s.textureCompression = TextureImporterCompression.Compressed;
                s.crunchedCompression = true;
                s.compressionQuality = 50;
                ti.SetPlatformTextureSettings(s);
                ti.SaveAndReimport();
                tex++;
            }
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets" }))
            {
                var ai = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as AudioImporter;
                if (ai == null) { audioSkipped++; continue; }
                AudioImporterSampleSettings a = ai.GetOverrideSampleSettings(Platform);
                if (ai.ContainsSampleSettingsOverride(Platform) && a.compressionFormat == AudioCompressionFormat.AAC && Mathf.Approximately(a.quality, 0.4f)) { audioSkipped++; continue; }
                a.compressionFormat = AudioCompressionFormat.AAC;
                a.quality = 0.4f;
                a.loadType = AudioClipLoadType.CompressedInMemory;
                ai.SetOverrideSampleSettings(Platform, a);
                ai.SaveAndReimport();
                audio++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        File.WriteAllText(reportPath, "DONE " + System.DateTime.Now + "\nTextures shrunk: " + tex + " (skipped " + texSkipped +
            ")\nAudio clips compressed: " + audio + " (skipped " + audioSkipped + ")\n");
        Debug.Log("WebGL shrink done (full size kept for " + spriteTextures.Count + " sprite textures): " + tex + " textures, " + audio + " audio clips.");
    }
    // GUIDs of textures referenced by native Sprite assets (.asset files whose object is a Sprite, class 213).
    private static HashSet<string> SpriteAssetTextureGuids()
    {
        var result = new HashSet<string>();
        var rx = new Regex(@"m_RD:\s+serializedVersion: \d+\s+texture: \{fileID: \d+, guid: (\w+)");
        var rxSheet = new Regex(@"\n  spriteSheet: \{fileID: 2800000, guid: (\w+)");
        foreach (string file in Directory.GetFiles(Application.dataPath, "*.asset", SearchOption.AllDirectories))
        {
            string head;
            using (var r = new StreamReader(file)) { char[] buf = new char[200]; int n = r.Read(buf, 0, 200); head = new string(buf, 0, n); }
            if (head.Contains("--- !u!213 "))
            {
                foreach (Match m in rx.Matches(File.ReadAllText(file))) result.Add(m.Groups[1].Value);
            }
            else if (head.Contains("--- !u!114 ") && new FileInfo(file).Length < 4 * 1024 * 1024)
            {
                // TextMeshPro sprite assets store glyph rects in pixels of their sprite sheet.
                foreach (Match m in rxSheet.Matches(File.ReadAllText(file))) result.Add(m.Groups[1].Value);
            }
        }
        return result;
    }
}

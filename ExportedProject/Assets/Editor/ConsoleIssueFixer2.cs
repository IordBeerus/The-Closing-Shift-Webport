// Tools > Fix Console Issues (Pass 2). Backs up every file it changes to ConsoleFixBackup/ first; writes console-fix2-report.txt.
//  1. Ripped mesh assets still carry the original build's "bake convex collision" usage flag (m_MeshUsageFlags bit 8),
//     so Unity cooks them as convex on load and during builds and warns, even though no convex collider uses them.
//     Clears that bit on meshes that fail a convex bake and that no convex MeshCollider in any scene or prefab uses.
//  2. Moves Assets/Resources/VLBEditorData.asset (an empty asset whose editor-only script is not in the project)
//     to the Recycle Bin if nothing references it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class ConsoleIssueFixer2
{
    private const int ConvexUsageBit = 8;
    private static string projectRoot;
    private static StringBuilder log;
    private static volatile bool convexWarned;

    [MenuItem("Tools/Fix Console Issues (Pass 2)")]
    private static void Run()
    {
        projectRoot = Path.GetDirectoryName(Application.dataPath);
        log = new StringBuilder();
        string reportPath = Path.Combine(projectRoot, "console-fix2-report.txt");
        if (EditorApplication.isPlayingOrWillChangePlaymode) { File.WriteAllText(reportPath, "Aborted: leave Play mode first."); return; }
        try
        {
            FixUsageFlags();
            log.AppendLine();
            RemoveVlbEditorData();
        }
        catch (Exception e) { log.AppendLine("EXCEPTION: " + e); }
        finally
        {
            EditorUtility.ClearProgressBar();
            File.WriteAllText(reportPath, log.ToString());
            Debug.Log("Console fix pass 2 finished. Report: " + reportPath);
        }
    }

    private static void Backup(string assetPath)
    {
        string src = Path.Combine(projectRoot, assetPath);
        string dst = Path.Combine(projectRoot, "ConsoleFixBackup", assetPath);
        if (File.Exists(dst)) return;
        Directory.CreateDirectory(Path.GetDirectoryName(dst));
        File.Copy(src, dst);
    }

    private static bool CapturesConvexWarning(Action a)
    {
        convexWarned = false;
        Application.LogCallback cb = (cond, st, type) => { if (cond != null && cond.Contains("Couldn't create a Convex Mesh")) convexWarned = true; };
        Application.logMessageReceivedThreaded += cb;
        try { a(); }
        finally { Application.logMessageReceivedThreaded -= cb; }
        return convexWarned;
    }

    private static string[] TextAssetFiles(params string[] exts)
    {
        string[] skipDirs = { "Mesh", "Texture2D", "Texture3D", "Texture2DArray", "Cubemap", "AudioClip", "AnimationClip", "Font", "Shader", "ComputeShader", "VideoClip", "Sprite", "NavMeshData" };
        return Directory.GetFiles(Application.dataPath, "*.*", SearchOption.AllDirectories)
            .Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Where(f =>
            {
                string rel = f.Substring(Application.dataPath.Length + 1).Replace('\\', '/');
                string top = rel.Contains("/") ? rel.Substring(0, rel.IndexOf('/')) : "";
                return !skipDirs.Contains(top);
            }).ToArray();
    }

    private static void FixUsageFlags()
    {
        log.AppendLine("=== 1. CONVEX USAGE FLAG ON MESH ASSETS ===");
        // Every mesh a convex MeshCollider uses, from the YAML of all scenes and prefabs.
        var convexUsed = new HashSet<string>();
        string[] files = TextAssetFiles(".unity", ".prefab");
        foreach (string f in files)
        {
            string text = File.ReadAllText(f);
            MatchCollection heads = Regex.Matches(text, @"^--- !u!(\d+) &", RegexOptions.Multiline);
            for (int i = 0; i < heads.Count; i++)
            {
                if (heads[i].Groups[1].Value != "64") continue;
                int end = i + 1 < heads.Count ? heads[i + 1].Index : text.Length;
                string body = text.Substring(heads[i].Index, end - heads[i].Index);
                if (!Regex.IsMatch(body, @"^  m_Convex: 1\s*$", RegexOptions.Multiline)) continue;
                Match m = Regex.Match(body, @"m_Mesh: \{fileID: -?\d+, guid: ([0-9a-f]{32})");
                if (m.Success) convexUsed.Add(m.Groups[1].Value);
            }
        }
        log.AppendLine("  scanned " + files.Length + " scenes/prefabs; meshes used by convex colliders: " + convexUsed.Count);

        string[] paths = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().Where(p => p.EndsWith(".asset")).ToArray();
        var changed = new List<string>();
        for (int i = 0; i < paths.Length; i++)
        {
            if (i % 50 == 0) EditorUtility.DisplayProgressBar("Fix Console Issues (Pass 2)", "Meshes " + i + "/" + paths.Length, (float)i / paths.Length);
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(paths[i]);
            if (mesh == null) continue;
            var so = new SerializedObject(mesh);
            SerializedProperty flags = so.FindProperty("m_MeshUsageFlags");
            if (flags == null) { log.AppendLine("  no m_MeshUsageFlags on " + paths[i]); continue; }
            if ((flags.intValue & ConvexUsageBit) == 0) continue;
            Mesh m2 = mesh;
            if (!CapturesConvexWarning(() => Physics.BakeMesh(m2.GetInstanceID(), true))) continue;
            string guid = AssetDatabase.AssetPathToGUID(paths[i]);
            if (convexUsed.Contains(guid)) { log.AppendLine("  LEFT AS IS (a convex collider uses it): " + paths[i]); continue; }
            Backup(paths[i]);
            int before = flags.intValue;
            flags.intValue = before & ~ConvexUsageBit;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(mesh);
            changed.Add(paths[i]);
            log.AppendLine("  " + paths[i] + " (" + mesh.name + "): usage flags " + before + " -> " + flags.intValue);
        }
        AssetDatabase.SaveAssets();
        EditorUtility.ClearProgressBar();

        // Verify: reload each changed mesh from disk and make sure loading it no longer warns.
        foreach (string p in changed)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(p);
            Resources.UnloadAsset(mesh);
            Mesh reloaded = null;
            bool warned = CapturesConvexWarning(() => { reloaded = AssetDatabase.LoadAssetAtPath<Mesh>(p); var v = reloaded.vertexCount; });
            int now = new SerializedObject(reloaded).FindProperty("m_MeshUsageFlags").intValue;
            log.AppendLine("  verify " + p + ": flags=" + now + (warned ? "  STILL WARNS ON LOAD" : "  ok"));
        }
        log.AppendLine("  meshes changed: " + changed.Count);
    }

    private static void RemoveVlbEditorData()
    {
        log.AppendLine("=== 2. VLBEditorData ===");
        const string path = "Assets/Resources/VLBEditorData.asset";
        var asset = AssetDatabase.LoadMainAssetAtPath(path);
        if (asset == null && !File.Exists(Path.Combine(projectRoot, path))) { log.AppendLine("  already gone"); return; }
        string guid = AssetDatabase.AssetPathToGUID(path);
        var hits = new List<string>();
        foreach (string f in Directory.GetFiles(Application.dataPath, "*.cs", SearchOption.AllDirectories))
            if (File.ReadAllText(f).Contains("VLBEditorData")) hits.Add(f);
        foreach (string f in TextAssetFiles(".unity", ".prefab", ".asset", ".playable", ".controller", ".overrideController", ".mat"))
        {
            if (f.Replace('\\', '/').EndsWith(path)) continue;
            if (File.ReadAllText(f).Contains(guid)) hits.Add(f);
        }
        if (hits.Count > 0)
        {
            log.AppendLine("  LEFT AS IS, referenced by:");
            foreach (string h in hits) log.AppendLine("    " + h);
            return;
        }
        Backup(path);
        Backup(path + ".meta");
        bool ok = AssetDatabase.MoveAssetToTrash(path);
        log.AppendLine("  nothing references it; moved to the Recycle Bin: " + ok + " (copy kept in ConsoleFixBackup)");
    }
}

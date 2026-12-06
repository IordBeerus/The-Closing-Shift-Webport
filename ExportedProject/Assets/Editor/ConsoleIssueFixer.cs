// Tools > Fix Console Issues. Backs up every file it changes to ConsoleFixBackup/ (outside Assets) first,
// checks each change before writing it, and writes console-fix-report.txt.
//  1. Removes components whose script is missing (the "Script attached to ... is missing" warnings).
//  2. Points 14 vehicle convex MeshColliders at simplified hull meshes (the "Couldn't create a Convex Mesh" warnings).
//  3. Strips garbage skinning data from the ripped "Decal Mesh" assets (the "Bone index is not within the number of bones" errors).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ConsoleIssueFixer
{
    private struct MissingTarget
    {
        public string path; public int expected; public int expectedRefs;
        public MissingTarget(string p, int e, int r) { path = p; expected = e; expectedRefs = r; }
    }

    private static readonly MissingTarget[] MissingTargets =
    {
        new MissingTarget("Assets/Resources/BCG_FPSController.prefab", 3, 0),
        new MissingTarget("Assets/Resources/setup/mainmenu/MENUMANAGER.prefab", 1, 0),
        new MissingTarget("Assets/Resources/setup/SceneLoader.prefab", 2, 0),
        new MissingTarget("Assets/Scenes/TCS_MainMenu.unity", 1, 87),
        new MissingTarget("Assets/Scenes/TCS_MainScene.unity", 5, 0),
    };

    // old collider mesh guid -> simplified hull mesh guid
    private static readonly string[,] ConvexMap =
    {
        { "d36c6809fdd54934b855ab00ecd0d530", "e7cf77c4bef7458594546d1298f70ea0" },
        { "d1bbaa690a84a4949b0df283465c7680", "1dcfbb3ba8254546b40ac7e10d94c18f" },
        { "0b8799cd11818ce4abc9734a740e404e", "93ae139b06104789a517fec5aa1ed745" },
        { "72896a625e1918e4ca433c77101f4ef8", "0b2e995d7b954f2f8b87100594eab11b" },
        { "a043efb6a9b0e8c4899821ac31d27c19", "5628fcc3d3134139b289a0c010a3642f" },
        { "75c938e305cab67488ee41a18f368e30", "702d03a349c74381903d41792b6a2dbe" },
        { "74532db9fc8400f47924c413ba75128e", "5479618fd3d445c99896f1e807d809dc" },
        { "025e08627e29b2d4e93037a07bbf18bf", "e240a436fec24f02a4098d30c7b69816" },
        { "e3dcb131d7690b74d8354fdca856842f", "2117df065d954e439b3bdda63ccac40b" },
        { "1a763f1f6e5d6f548913ee04364ab0b9", "274363a544024d289f214903ec285009" },
        { "671090fdd0317f847be50368fdf42816", "aa68eee5e485478abf7f63dd0e7bd727" },
        { "438d3be9ff1202f4396263e6f377315d", "bad468a25a6d4b9c8e7c412b7bd6e857" },
        { "c13ada2cc1302df45b12197438108c68", "aec5c54b39dd479eb875cfab6dea753c" },
        { "a6c82224a5e754944abce8a4941b7f57", "f5d7f68372464103842382a17fd387fd" }
    };

    private static readonly string[] ConvexPrefabs =
    {
        "Assets/GameObject/Coupe.prefab", "Assets/GameObject/Jeep.prefab", "Assets/GameObject/M3_E36.prefab",
        "Assets/GameObject/M3_E46.prefab", "Assets/GameObject/Model_Skyline.prefab", "Assets/GameObject/Pickup.prefab",
        "Assets/GameObject/Sedan.prefab", "Assets/GameObject/Skala.prefab", "Assets/GameObject/T-100.prefab"
    };
    private static readonly int[] ConvexExpected = { 1, 2, 1, 4, 1, 1, 1, 1, 2 };

    private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
    private static string projectRoot;
    private static string backupRoot;
    private static StringBuilder log;

    [MenuItem("Tools/Fix Console Issues")]
    private static void Run()
    {
        projectRoot = Path.GetDirectoryName(Application.dataPath);
        backupRoot = Path.Combine(projectRoot, "ConsoleFixBackup");
        log = new StringBuilder();
        string reportPath = Path.Combine(projectRoot, "console-fix-report.txt");

        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            File.WriteAllText(reportPath, "Aborted: leave Play mode first.");
            return;
        }
        var openScenes = new List<string>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene s = SceneManager.GetSceneAt(i);
            if (s.isDirty)
            {
                File.WriteAllText(reportPath, "Aborted: scene " + s.path + " has unsaved changes.");
                return;
            }
            if (!string.IsNullOrEmpty(s.path)) openScenes.Add(s.path);
        }

        try
        {
            AssetDatabase.Refresh();
            // Close the open scenes so their files can be edited safely.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            log.AppendLine("=== 1. MISSING SCRIPTS ===");
            HashSet<string> externalHits = FindExternalPrefabComponentRefs();
            foreach (MissingTarget t in MissingTargets) RemoveMissingScripts(t, externalHits);

            log.AppendLine();
            log.AppendLine("=== 2. CONVEX COLLIDERS ===");
            FixConvexColliders();

            AssetDatabase.Refresh();

            log.AppendLine();
            log.AppendLine("=== 3. DECAL MESH BONE DATA ===");
            FixDecalMeshes();
        }
        catch (Exception e)
        {
            log.AppendLine("EXCEPTION: " + e);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            try
            {
                if (openScenes.Count > 0)
                {
                    EditorSceneManager.OpenScene(openScenes[0], OpenSceneMode.Single);
                    for (int i = 1; i < openScenes.Count; i++) EditorSceneManager.OpenScene(openScenes[i], OpenSceneMode.Additive);
                }
            }
            catch (Exception e) { log.AppendLine("Reopen scene failed: " + e.Message); }
            File.WriteAllText(reportPath, log.ToString());
            Debug.Log("Console fix finished. Report: " + reportPath);
        }
    }

    // ---------- helpers ----------

    private static void Backup(string assetPath)
    {
        string src = Path.Combine(projectRoot, assetPath);
        string dst = Path.Combine(backupRoot, assetPath);
        if (File.Exists(dst)) return; // keep the first (original) copy
        Directory.CreateDirectory(Path.GetDirectoryName(dst));
        File.Copy(src, dst);
    }

    private struct Block { public string cls; public string anchor; public int start; public int end; }

    private static List<Block> ParseBlocks(string text)
    {
        var list = new List<Block>();
        MatchCollection m = Regex.Matches(text, @"^--- !u!(\d+) &(-?\d+)( stripped)?", RegexOptions.Multiline);
        for (int i = 0; i < m.Count; i++)
        {
            list.Add(new Block
            {
                cls = m[i].Groups[1].Value,
                anchor = m[i].Groups[2].Value,
                start = m[i].Index,
                end = i + 1 < m.Count ? m[i + 1].Index : text.Length
            });
        }
        return list;
    }

    private static int CountOf(string text, string s)
    {
        int n = 0, i = 0;
        while ((i = text.IndexOf(s, i, StringComparison.Ordinal)) >= 0) { n++; i += s.Length; }
        return n;
    }

    private static readonly Dictionary<string, HashSet<long>> dllScripts = new Dictionary<string, HashSet<long>>();

    private static bool ScriptMissing(long fileId, string guid)
    {
        if (string.IsNullOrEmpty(guid)) return true;
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path)) return true;
        if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
        {
            var ms = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            return ms == null || ms.GetClass() == null;
        }
        if (path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
        {
            HashSet<long> ids;
            if (!dllScripts.TryGetValue(path, out ids))
            {
                ids = new HashSet<long>();
                foreach (UnityEngine.Object o in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    var ms = o as MonoScript;
                    string g; long id;
                    if (ms != null && ms.GetClass() != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out g, out id)) ids.Add(id);
                }
                dllScripts[path] = ids;
            }
            return !ids.Contains(fileId);
        }
        return false;
    }

    // ---------- 1. missing scripts ----------

    // Returns "guid:anchor" keys of prefab components that some other file references.
    private static HashSet<string> FindExternalPrefabComponentRefs()
    {
        var hits = new HashSet<string>();
        var wanted = new Dictionary<string, List<string>>(); // guid -> anchors
        foreach (MissingTarget t in MissingTargets)
        {
            if (!t.path.EndsWith(".prefab")) continue;
            string text = File.ReadAllText(Path.Combine(projectRoot, t.path));
            var anchors = new List<string>();
            foreach (Block b in ParseBlocks(text))
            {
                if (b.cls != "114") continue;
                Match sm = Regex.Match(text.Substring(b.start, b.end - b.start), @"m_Script: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}");
                if (sm.Success && ScriptMissing(long.Parse(sm.Groups[1].Value), sm.Groups[2].Success ? sm.Groups[2].Value : "")) anchors.Add(b.anchor);
            }
            wanted[AssetDatabase.AssetPathToGUID(t.path)] = anchors;
        }
        string[] skipDirs = { "Mesh", "Texture2D", "Texture3D", "Texture2DArray", "Cubemap", "AudioClip", "AnimationClip", "Font", "Shader", "ComputeShader", "VideoClip", "Sprite", "NavMeshData" };
        string[] exts = { ".unity", ".prefab", ".asset", ".playable", ".controller", ".overrideController" };
        var files = Directory.GetFiles(Application.dataPath, "*.*", SearchOption.AllDirectories)
            .Where(f => exts.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Where(f =>
            {
                string rel = f.Substring(Application.dataPath.Length + 1).Replace('\\', '/');
                string top = rel.Contains("/") ? rel.Substring(0, rel.IndexOf('/')) : "";
                return !skipDirs.Contains(top);
            }).ToArray();
        for (int i = 0; i < files.Length; i++)
        {
            if (i % 100 == 0) EditorUtility.DisplayProgressBar("Fix Console Issues", "Checking references " + i + "/" + files.Length, (float)i / files.Length);
            string text = File.ReadAllText(files[i]);
            foreach (var kv in wanted)
            {
                if (text.IndexOf(kv.Key, StringComparison.Ordinal) < 0) continue;
                foreach (string a in kv.Value)
                    if (text.IndexOf("fileID: " + a + ", guid: " + kv.Key, StringComparison.Ordinal) >= 0)
                    {
                        hits.Add(kv.Key + ":" + a);
                        log.AppendLine("  external reference to " + a + " found in " + files[i]);
                    }
            }
        }
        EditorUtility.ClearProgressBar();
        log.AppendLine("  scanned " + files.Length + " files for references to prefab components; hits: " + hits.Count);
        return hits;
    }

    private static void RemoveMissingScripts(MissingTarget t, HashSet<string> externalHits)
    {
        string full = Path.Combine(projectRoot, t.path);
        string text = File.ReadAllText(full);
        string nl = text.Contains("\r\n") ? "\r\n" : "\n";
        List<Block> blocks = ParseBlocks(text);
        var goBlocks = blocks.Where(b => b.cls == "1").ToDictionary(b => b.anchor, b => b);
        var targets = new List<Block>();
        var targetGo = new Dictionary<string, string>();
        foreach (Block b in blocks)
        {
            if (b.cls != "114") continue;
            string body = text.Substring(b.start, b.end - b.start);
            Match sm = Regex.Match(body, @"m_Script: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}");
            if (!sm.Success || !ScriptMissing(long.Parse(sm.Groups[1].Value), sm.Groups[2].Success ? sm.Groups[2].Value : "")) continue;
            Match gm = Regex.Match(body, @"m_GameObject: \{fileID: (-?\d+)\}");
            if (!gm.Success) { log.AppendLine("SKIP " + t.path + ": component &" + b.anchor + " has no m_GameObject"); return; }
            targets.Add(b);
            targetGo[b.anchor] = gm.Groups[1].Value;
        }
        if (targets.Count != t.expected)
        {
            log.AppendLine("SKIP " + t.path + ": found " + targets.Count + " missing-script components, expected " + t.expected);
            return;
        }
        string guid = AssetDatabase.AssetPathToGUID(t.path);
        int refTotal = 0;
        foreach (Block b in targets)
        {
            if (externalHits.Contains(guid + ":" + b.anchor)) { log.AppendLine("SKIP " + t.path + ": &" + b.anchor + " is referenced by another file"); return; }
            string compLine = "  - component: {fileID: " + b.anchor + "}" + nl;
            Block go;
            if (!goBlocks.TryGetValue(targetGo[b.anchor], out go)) { log.AppendLine("SKIP " + t.path + ": GameObject &" + targetGo[b.anchor] + " not found"); return; }
            if (CountOf(text, compLine) != 1 || CountOf(text.Substring(go.start, go.end - go.start), compLine) != 1)
            {
                log.AppendLine("SKIP " + t.path + ": component list entry for &" + b.anchor + " not found exactly once");
                return;
            }
            refTotal += CountOf(text, "{fileID: " + b.anchor + "}") - 1;
        }
        if (refTotal != t.expectedRefs)
        {
            log.AppendLine("SKIP " + t.path + ": " + refTotal + " references to the components, expected " + t.expectedRefs);
            return;
        }

        Backup(t.path);
        int before = text.Length;
        foreach (Block b in targets.OrderByDescending(b => b.start)) text = text.Remove(b.start, b.end - b.start);
        int nulled = 0;
        foreach (Block b in targets)
        {
            text = text.Replace("  - component: {fileID: " + b.anchor + "}" + nl, "");
            string r = "{fileID: " + b.anchor + "}";
            nulled += CountOf(text, r);
            text = text.Replace(r, "{fileID: 0}");
        }
        File.WriteAllText(full, text, Utf8);
        foreach (Block b in targets)
            log.AppendLine("  removed &" + b.anchor + " from GameObject &" + targetGo[b.anchor] + " in " + t.path);
        log.AppendLine("  " + t.path + ": " + targets.Count + " components removed, " + nulled + " references set to None, " + (before - text.Length) + " characters removed");
    }

    // ---------- 2. convex colliders ----------

    private static volatile bool convexWarned;

    private static bool FailsConvexBake(Mesh m)
    {
        convexWarned = false;
        Application.LogCallback cb = (cond, st, type) => { if (cond != null && cond.Contains("Couldn't create a Convex Mesh")) convexWarned = true; };
        Application.logMessageReceivedThreaded += cb;
        try { Physics.BakeMesh(m.GetInstanceID(), true); }
        finally { Application.logMessageReceivedThreaded -= cb; }
        return convexWarned;
    }

    private static void FixConvexColliders()
    {
        int pairs = ConvexMap.GetLength(0);
        for (int i = 0; i < pairs; i++)
        {
            string newPath = AssetDatabase.GUIDToAssetPath(ConvexMap[i, 1]);
            Mesh nm = string.IsNullOrEmpty(newPath) ? null : AssetDatabase.LoadAssetAtPath<Mesh>(newPath);
            if (nm == null) { log.AppendLine("SKIP all colliders: hull mesh " + ConvexMap[i, 1] + " is not imported"); return; }
            if (FailsConvexBake(nm)) { log.AppendLine("SKIP all colliders: hull mesh " + newPath + " is still over the limit"); return; }
            log.AppendLine("  hull ok: " + newPath + " (" + nm.vertexCount + " verts, " + nm.triangles.Length / 3 + " tris)");
        }
        for (int p = 0; p < ConvexPrefabs.Length; p++)
        {
            string path = ConvexPrefabs[p];
            string full = Path.Combine(projectRoot, path);
            string text = File.ReadAllText(full);
            var edits = new List<KeyValuePair<Block, string>>();
            foreach (Block b in ParseBlocks(text))
            {
                if (b.cls != "64") continue;
                string body = text.Substring(b.start, b.end - b.start);
                if (!Regex.IsMatch(body, @"^  m_Convex: 1\s*$", RegexOptions.Multiline)) continue;
                for (int i = 0; i < pairs; i++)
                {
                    string oldRef = "m_Mesh: {fileID: 4300000, guid: " + ConvexMap[i, 0] + ", type: 2}";
                    if (CountOf(body, oldRef) == 1)
                    {
                        edits.Add(new KeyValuePair<Block, string>(b, body.Replace(oldRef, "m_Mesh: {fileID: 4300000, guid: " + ConvexMap[i, 1] + ", type: 2}")));
                        break;
                    }
                }
            }
            if (edits.Count != ConvexExpected[p])
            {
                log.AppendLine("SKIP " + path + ": " + edits.Count + " colliders matched, expected " + ConvexExpected[p]);
                continue;
            }
            Backup(path);
            foreach (var e in edits.OrderByDescending(e => e.Key.start))
                text = text.Remove(e.Key.start, e.Key.end - e.Key.start).Insert(e.Key.start, e.Value);
            File.WriteAllText(full, text, Utf8);
            foreach (var e in edits) log.AppendLine("  " + path + ": MeshCollider &" + e.Key.anchor + " now uses its simplified hull");
        }
    }

    // ---------- 3. decal meshes ----------

    private static void BoneStats(Mesh m, out int maxAny, out int count)
    {
        maxAny = -1; count = 0;
        var w = m.GetAllBoneWeights();
        count = w.Length;
        for (int i = 0; i < w.Length; i++) if (w[i].boneIndex > maxAny) maxAny = w[i].boneIndex;
    }

    private static void FixDecalMeshes()
    {
        string[] paths = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().ToArray();
        var bad = new List<KeyValuePair<string, Mesh>>();
        for (int i = 0; i < paths.Length; i++)
        {
            if (i % 50 == 0) EditorUtility.DisplayProgressBar("Fix Console Issues", "Scanning meshes " + i + "/" + paths.Length, (float)i / paths.Length);
            if (!paths[i].EndsWith(".asset")) continue;
            Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(paths[i]);
            if (m == null) continue;
            int maxAny, count;
            BoneStats(m, out maxAny, out count);
            if (count > 0 && maxAny >= m.bindposes.Length) bad.Add(new KeyValuePair<string, Mesh>(paths[i], m));
        }
        EditorUtility.ClearProgressBar();
        log.AppendLine("  meshes with bone indices past their bind poses: " + bad.Count);
        int fixedCount = 0;
        foreach (var kv in bad)
        {
            if (!kv.Value.name.StartsWith("Decal Mesh")) { log.AppendLine("SKIP " + kv.Key + ": not a decal mesh (" + kv.Value.name + ")"); continue; }
            Backup(kv.Key);
            string why;
            if (RebuildWithoutSkin(kv.Value, out why))
            {
                EditorUtility.SetDirty(kv.Value);
                fixedCount++;
                log.AppendLine("  cleared skin data: " + kv.Key);
            }
            else
            {
                Resources.UnloadAsset(kv.Value);
                log.AppendLine("SKIP " + kv.Key + ": " + why);
            }
        }
        AssetDatabase.SaveAssets();
        log.AppendLine("  " + fixedCount + " decal meshes saved");
    }

    // Compares vectors component by component with float.Equals, so NaN matches NaN (ripped data can contain NaN).
    private class BitwiseComparer<T> : IEqualityComparer<T>
    {
        public bool Equals(T a, T b)
        {
            object x = a, y = b;
            if (x is Vector2) { Vector2 p = (Vector2)x, q = (Vector2)y; return p.x.Equals(q.x) && p.y.Equals(q.y); }
            if (x is Vector3) { Vector3 p = (Vector3)x, q = (Vector3)y; return p.x.Equals(q.x) && p.y.Equals(q.y) && p.z.Equals(q.z); }
            if (x is Vector4) { Vector4 p = (Vector4)x, q = (Vector4)y; return p.x.Equals(q.x) && p.y.Equals(q.y) && p.z.Equals(q.z) && p.w.Equals(q.w); }
            if (x is Color) { Color p = (Color)x, q = (Color)y; return p.r.Equals(q.r) && p.g.Equals(q.g) && p.b.Equals(q.b) && p.a.Equals(q.a); }
            return EqualityComparer<T>.Default.Equals(a, b);
        }
        public int GetHashCode(T o) { return 0; }
    }

    private static bool RebuildWithoutSkin(Mesh m, out string why)
    {
        why = "";
        if (m.blendShapeCount > 0) { why = "has blend shapes"; return false; }
        if (m.GetVertexAttributeFormat(VertexAttribute.Position) != VertexAttributeFormat.Float32) { why = "positions are not float32"; return false; }

        Vector3[] v = m.vertices;
        Vector3[] n = m.HasVertexAttribute(VertexAttribute.Normal) ? m.normals : null;
        Vector4[] tg = m.HasVertexAttribute(VertexAttribute.Tangent) ? m.tangents : null;
        bool hasC = m.HasVertexAttribute(VertexAttribute.Color);
        bool c32 = hasC && m.GetVertexAttributeFormat(VertexAttribute.Color) == VertexAttributeFormat.UNorm8;
        Color[] col = hasC && !c32 ? m.colors : null;
        Color32[] col32 = c32 ? m.colors32 : null;
        var uv2 = new List<Vector2>[8]; var uv3 = new List<Vector3>[8]; var uv4 = new List<Vector4>[8];
        for (int ch = 0; ch < 8; ch++)
        {
            var attr = (VertexAttribute)((int)VertexAttribute.TexCoord0 + ch);
            if (!m.HasVertexAttribute(attr)) continue;
            int dim = m.GetVertexAttributeDimension(attr);
            if (dim == 2) { uv2[ch] = new List<Vector2>(); m.GetUVs(ch, uv2[ch]); }
            else if (dim == 3) { uv3[ch] = new List<Vector3>(); m.GetUVs(ch, uv3[ch]); }
            else if (dim == 4) { uv4[ch] = new List<Vector4>(); m.GetUVs(ch, uv4[ch]); }
            else { why = "uv" + ch + " has dimension " + dim; return false; }
        }
        int sc = m.subMeshCount;
        var idx = new int[sc][]; var top = new MeshTopology[sc]; var bv = new int[sc];
        for (int i = 0; i < sc; i++) { top[i] = m.GetTopology(i); bv[i] = (int)m.GetBaseVertex(i); idx[i] = m.GetIndices(i, false); }
        IndexFormat fmt = m.indexFormat;
        Bounds bounds = m.bounds;

        m.Clear(false);
        m.indexFormat = fmt;
        m.vertices = v;
        if (n != null) m.normals = n;
        if (tg != null) m.tangents = tg;
        if (col != null) m.colors = col;
        if (col32 != null) m.colors32 = col32;
        for (int ch = 0; ch < 8; ch++)
        {
            if (uv2[ch] != null) m.SetUVs(ch, uv2[ch]);
            else if (uv3[ch] != null) m.SetUVs(ch, uv3[ch]);
            else if (uv4[ch] != null) m.SetUVs(ch, uv4[ch]);
        }
        m.subMeshCount = sc;
        for (int i = 0; i < sc; i++) m.SetIndices(idx[i], top[i], i, false, bv[i]);
        m.bindposes = new Matrix4x4[0];
        m.bounds = bounds;

        // verify
        if (m.GetAllBoneWeights().Length != 0) { why = "bone weights still present"; return false; }
        if (m.HasVertexAttribute(VertexAttribute.BlendIndices) || m.HasVertexAttribute(VertexAttribute.BlendWeight)) { why = "blend channels still present"; return false; }
        if (!m.vertices.SequenceEqual(v, new BitwiseComparer<Vector3>())) { why = "vertex positions changed"; return false; }
        if (n != null && !m.normals.SequenceEqual(n, new BitwiseComparer<Vector3>())) { why = "normals changed"; return false; }
        if (tg != null && !m.tangents.SequenceEqual(tg, new BitwiseComparer<Vector4>())) { why = "tangents changed"; return false; }
        if (col != null && !m.colors.SequenceEqual(col, new BitwiseComparer<Color>())) { why = "colors changed"; return false; }
        if (col32 != null && !m.colors32.Select(c => c.r | c.g << 8 | c.b << 16 | c.a << 24).SequenceEqual(col32.Select(c => c.r | c.g << 8 | c.b << 16 | c.a << 24))) { why = "colors changed"; return false; }
        for (int ch = 0; ch < 8; ch++)
        {
            if (uv2[ch] != null) { var l = new List<Vector2>(); m.GetUVs(ch, l); if (!l.SequenceEqual(uv2[ch], new BitwiseComparer<Vector2>())) { why = "uv" + ch + " changed"; return false; } }
            if (uv3[ch] != null) { var l = new List<Vector3>(); m.GetUVs(ch, l); if (!l.SequenceEqual(uv3[ch], new BitwiseComparer<Vector3>())) { why = "uv" + ch + " changed"; return false; } }
            if (uv4[ch] != null) { var l = new List<Vector4>(); m.GetUVs(ch, l); if (!l.SequenceEqual(uv4[ch], new BitwiseComparer<Vector4>())) { why = "uv" + ch + " changed"; return false; } }
        }
        if (m.subMeshCount != sc) { why = "submesh count changed"; return false; }
        for (int i = 0; i < sc; i++)
            if (m.GetTopology(i) != top[i] || (int)m.GetBaseVertex(i) != bv[i] || !m.GetIndices(i, false).SequenceEqual(idx[i])) { why = "indices changed"; return false; }
        return true;
    }
}

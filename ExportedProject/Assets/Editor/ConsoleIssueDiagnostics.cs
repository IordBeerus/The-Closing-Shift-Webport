// Tools > Diagnose Console Issues: read-only scan. Writes console-diagnose.txt in the project folder.
// Reports convex MeshColliders over PhysX's 255-polygon limit, skinned meshes with bad bone indices,
// and components whose script is missing (with every place in the file that references them).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConsoleIssueDiagnostics
{
    private static readonly string[] ScenePaths = { "Assets/Scenes/TCS_MainMenu.unity", "Assets/Scenes/TCS_MainScene.unity" };

    private static readonly Dictionary<Mesh, bool> bakeCache = new Dictionary<Mesh, bool>();
    private static readonly List<string> convexLines = new List<string>();
    private static readonly List<string> skinLines = new List<string>();
    private static readonly List<string> missingLines = new List<string>();
    private static readonly HashSet<string> filesWithMissing = new HashSet<string>();
    private static int convexOk;
    private static volatile bool convexWarned;

    [MenuItem("Tools/Diagnose Console Issues")]
    private static void Run()
    {
        bakeCache.Clear(); convexLines.Clear(); skinLines.Clear(); missingLines.Clear(); filesWithMissing.Clear(); convexOk = 0;
        var sb = new StringBuilder();
        try
        {
            string[] prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().OrderBy(p => p).ToArray();
            for (int i = 0; i < prefabs.Length; i++)
            {
                EditorUtility.DisplayProgressBar("Diagnose", prefabs[i], (float)i / prefabs.Length);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(prefabs[i]);
                if (root != null) Inspect(root, prefabs[i]);
            }
            foreach (string scenePath in ScenePaths)
            {
                EditorUtility.DisplayProgressBar("Diagnose", scenePath, 0.5f);
                Scene s = SceneManager.GetSceneByPath(scenePath);
                bool opened = false;
                if (!s.IsValid() || !s.isLoaded)
                {
                    s = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
                    opened = true;
                }
                foreach (GameObject root in s.GetRootGameObjects()) Inspect(root, scenePath);
                if (opened) EditorSceneManager.CloseScene(s, true);
            }

            sb.AppendLine("=== CONVEX COLLIDERS OVER LIMIT (" + convexLines.Count + "; " + convexOk + " convex colliders are fine) ===");
            foreach (string l in convexLines) sb.AppendLine(l);
            sb.AppendLine();
            sb.AppendLine("=== MESHES THAT FAIL A CONVEX BAKE ===");
            foreach (var kv in bakeCache.Where(k => k.Value)) sb.AppendLine(kv.Key.name + " | " + AssetDatabase.GetAssetPath(kv.Key) + " | guid=" + AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(kv.Key)) + " | verts=" + kv.Key.vertexCount);
            sb.AppendLine();

            sb.AppendLine("=== SKINNED MESH RENDERERS WITH BONE PROBLEMS ===");
            foreach (string l in skinLines) sb.AppendLine(l);
            sb.AppendLine();
            sb.AppendLine("=== MESH ASSETS WITH BONE INDEX >= BINDPOSE COUNT ===");
            string[] meshes = AssetDatabase.FindAssets("t:Mesh", new[] { "Assets" }).Select(AssetDatabase.GUIDToAssetPath).Distinct().ToArray();
            for (int i = 0; i < meshes.Length; i++)
            {
                if (i % 50 == 0) EditorUtility.DisplayProgressBar("Diagnose", "Meshes " + i + "/" + meshes.Length, (float)i / meshes.Length);
                foreach (Mesh m in AssetDatabase.LoadAllAssetsAtPath(meshes[i]).OfType<Mesh>())
                {
                    int maxAny, maxWeighted, count;
                    BoneStats(m, out maxAny, out maxWeighted, out count);
                    if (count > 0 && maxAny >= m.bindposes.Length)
                        sb.AppendLine(meshes[i] + " | mesh=" + m.name + " | bindposes=" + m.bindposes.Length + " | maxIndex=" + maxAny + " | maxWeightedIndex=" + maxWeighted + " | weights=" + count + " | verts=" + m.vertexCount);
                }
                if (i % 400 == 399) EditorUtility.UnloadUnusedAssetsImmediate();
            }
            sb.AppendLine();

            sb.AppendLine("=== GAMEOBJECTS WITH MISSING SCRIPTS ===");
            foreach (string l in missingLines) sb.AppendLine(l);
            sb.AppendLine();
            sb.AppendLine("=== MISSING-SCRIPT COMPONENTS IN THE FILES (with references) ===");
            foreach (string f in filesWithMissing.OrderBy(f => f)) AnalyzeYaml(f, sb);
        }
        catch (Exception e)
        {
            sb.AppendLine("EXCEPTION: " + e);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
        string outPath = Path.Combine(Path.GetDirectoryName(Application.dataPath), "console-diagnose.txt");
        File.WriteAllText(outPath, sb.ToString());
        Debug.Log("Console diagnostics written to " + outPath);
    }

    private static void Inspect(GameObject root, string owner)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            GameObject go = t.gameObject;
            string hp = HierPath(t);
            int missing = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
            if (missing > 0)
            {
                missingLines.Add(owner + " | " + hp + " | missing=" + missing);
                filesWithMissing.Add(owner);
            }
            foreach (MeshCollider c in go.GetComponents<MeshCollider>())
            {
                if (c == null || !c.convex || c.sharedMesh == null) continue;
                if (!FailsConvexBake(c.sharedMesh)) { convexOk++; continue; }
                Rigidbody rb = null;
                for (Transform p = t; p != null && rb == null; p = p.parent) rb = p.GetComponent<Rigidbody>();
                string rbText = rb == null ? "none" : (rb.isKinematic ? "kinematic" : "dynamic") + "@" + rb.name;
                convexLines.Add(owner + " | " + hp + " | mesh=" + c.sharedMesh.name + " | " + AssetDatabase.GetAssetPath(c.sharedMesh) +
                                " | rigidbody=" + rbText + " | trigger=" + c.isTrigger + " | enabled=" + c.enabled + " | active=" + go.activeInHierarchy);
            }
            foreach (SkinnedMeshRenderer r in go.GetComponents<SkinnedMeshRenderer>())
            {
                if (r == null || r.sharedMesh == null) continue;
                Mesh m = r.sharedMesh;
                int maxAny, maxWeighted, count;
                BoneStats(m, out maxAny, out maxWeighted, out count);
                Transform[] bones = r.bones;
                int nullBones = bones.Count(b => b == null);
                int bp = m.bindposes.Length;
                if (count > 0 && (maxAny >= bp || maxAny >= bones.Length || bones.Length != bp || nullBones > 0))
                    skinLines.Add(owner + " | " + hp + " | mesh=" + m.name + " | " + AssetDatabase.GetAssetPath(m) + " | bindposes=" + bp + " | bones=" + bones.Length +
                                  " | nullBones=" + nullBones + " | maxIndex=" + maxAny + " | maxWeightedIndex=" + maxWeighted + " | enabled=" + r.enabled + " | active=" + go.activeInHierarchy);
            }
        }
    }

    private static void BoneStats(Mesh m, out int maxAny, out int maxWeighted, out int count)
    {
        maxAny = -1; maxWeighted = -1; count = 0;
        try
        {
            var w = m.GetAllBoneWeights();
            count = w.Length;
            for (int i = 0; i < w.Length; i++)
            {
                if (w[i].boneIndex > maxAny) maxAny = w[i].boneIndex;
                if (w[i].weight > 0f && w[i].boneIndex > maxWeighted) maxWeighted = w[i].boneIndex;
            }
        }
        catch (Exception) { count = -1; }
    }

    private static bool FailsConvexBake(Mesh m)
    {
        bool cached;
        if (bakeCache.TryGetValue(m, out cached)) return cached;
        convexWarned = false;
        Application.LogCallback cb = (cond, st, type) => { if (cond != null && cond.Contains("Couldn't create a Convex Mesh")) convexWarned = true; };
        Application.logMessageReceivedThreaded += cb;
        try { Physics.BakeMesh(m.GetInstanceID(), true); }
        catch (Exception) { }
        finally { Application.logMessageReceivedThreaded -= cb; }
        bakeCache[m] = convexWarned;
        return convexWarned;
    }

    private static string HierPath(Transform t)
    {
        string p = t.name;
        for (Transform q = t.parent; q != null; q = q.parent) p = q.name + "/" + p;
        return p;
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

    private static void AnalyzeYaml(string assetPath, StringBuilder sb)
    {
        string full = Path.Combine(Path.GetDirectoryName(Application.dataPath), assetPath);
        string text = File.ReadAllText(full);
        var headers = Regex.Matches(text, @"^--- !u!(\d+) &(-?\d+)( stripped)?", RegexOptions.Multiline);
        var starts = new List<int>(); var classes = new List<string>(); var anchors = new List<string>();
        foreach (Match h in headers) { starts.Add(h.Index); classes.Add(h.Groups[1].Value); anchors.Add(h.Groups[2].Value); }
        var goNames = new Dictionary<string, string>();
        for (int b = 0; b < starts.Count; b++)
        {
            if (classes[b] != "1") continue;
            string body = text.Substring(starts[b], (b + 1 < starts.Count ? starts[b + 1] : text.Length) - starts[b]);
            Match n = Regex.Match(body, @"m_Name: (.*)");
            goNames[anchors[b]] = n.Success ? n.Groups[1].Value.Trim() : "?";
        }
        sb.AppendLine("--- " + assetPath);
        for (int b = 0; b < starts.Count; b++)
        {
            if (classes[b] != "114") continue;
            int end = b + 1 < starts.Count ? starts[b + 1] : text.Length;
            string body = text.Substring(starts[b], end - starts[b]);
            Match sm = Regex.Match(body, @"m_Script: \{fileID: (-?\d+)(?:, guid: ([0-9a-f]{32}), type: \d+)?\}");
            if (!sm.Success) continue;
            long fid = long.Parse(sm.Groups[1].Value);
            string guid = sm.Groups[2].Success ? sm.Groups[2].Value : "";
            if (!ScriptMissing(fid, guid)) continue;
            Match gm = Regex.Match(body, @"m_GameObject: \{fileID: (-?\d+)\}");
            string goId = gm.Success ? gm.Groups[1].Value : "?";
            string goName;
            if (!goNames.TryGetValue(goId, out goName)) goName = "?";
            var refs = new List<string>();
            foreach (Match r in Regex.Matches(text, @"fileID: " + Regex.Escape(anchors[b]) + @"[,}]"))
            {
                int blk = starts.BinarySearch(r.Index);
                if (blk < 0) blk = ~blk - 1;
                if (blk == b) continue;
                if (classes[blk] == "1" && anchors[blk] == goId) continue; // its own GameObject's component list
                int ls = text.LastIndexOf('\n', r.Index) + 1;
                int le = text.IndexOf('\n', r.Index); if (le < 0) le = text.Length;
                refs.Add("!u!" + classes[blk] + " &" + anchors[blk] + ": " + text.Substring(ls, le - ls).Trim());
            }
            var fields = body.Split('\n').Select(l => l.TrimEnd('\r')).SkipWhile(l => !l.Contains("m_EditorClassIdentifier")).Skip(1).Take(6).Select(l => l.Trim());
            sb.AppendLine("  &" + anchors[b] + " on '" + goName + "' (&" + goId + ") script guid=" + (guid == "" ? "none" : guid) + " fileID=" + fid +
                          " path='" + (guid == "" ? "" : AssetDatabase.GUIDToAssetPath(guid)) + "' refs=" + refs.Count + " fields=[" + string.Join("; ", fields) + "]");
            foreach (string r in refs.Take(8)) sb.AppendLine("      ref " + r);
        }
    }
}

// Tools > Replace Ripped Compute Shaders (one-time fix)
// AssetRipper exported compute shaders as compiled-only .asset files (Direct3D bytecode, no source).
// Unity crashes trying to compile them for other platforms (e.g. WebGL). This replaces each one with a
// valid .compute stub that keeps the same GUID and the same kernel names (kernels do nothing),
// updates references from "type: 2" to "type: 3", and backs up every file it changes or removes
// to <project>/ComputeShaderBackup. Writes compute-stub-report.txt.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class ComputeShaderStubber
{
    [MenuItem("Tools/Replace Ripped Compute Shaders")]
    private static void Run()
    {
        string root = Path.GetDirectoryName(Application.dataPath);
        string assets = Application.dataPath;
        string backup = Path.Combine(root, "ComputeShaderBackup");
        var report = new StringBuilder();
        var guids = new List<string>();

        foreach (string file in Directory.GetFiles(assets, "*.asset", SearchOption.AllDirectories))
        {
            string head;
            using (var r = new StreamReader(file)) { char[] buf = new char[200]; int n = r.Read(buf, 0, 200); head = new string(buf, 0, n); }
            if (!head.Contains("--- !u!72 &7200000")) continue;
            string meta = file + ".meta";
            if (!File.Exists(meta)) { report.AppendLine("SKIP (no meta): " + file); continue; }
            string text = File.ReadAllText(file);
            if (!text.Contains("\nComputeShader:")) continue;
            Match g = Regex.Match(File.ReadAllText(meta), @"guid: (\w+)");
            if (!g.Success) { report.AppendLine("SKIP (no guid): " + file); continue; }
            string guid = g.Groups[1].Value;

            var kernels = new List<string>();
            foreach (Match m in Regex.Matches(text, @"\n    - serializedVersion: 2\r?\n      name: (\S+)"))
                if (!kernels.Contains(m.Groups[1].Value)) kernels.Add(m.Groups[1].Value);
            if (kernels.Count == 0) { report.AppendLine("SKIP (no kernels found): " + file); continue; }

            string rel = file.Substring(root.Length + 1);
            string bak = Path.Combine(backup, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(bak));
            File.Copy(file, bak, true);
            File.Copy(meta, bak + ".meta", true);

            string name = Path.GetFileNameWithoutExtension(file);
            string compute = Path.Combine(Path.GetDirectoryName(file), name + ".compute");
            var src = new StringBuilder();
            src.AppendLine("// Stub replacing a compiled-only compute shader exported by AssetRipper.");
            src.AppendLine("// Same kernel names as the original; the kernels do nothing.");
            foreach (string k in kernels) src.AppendLine("#pragma kernel " + k);
            src.AppendLine();
            foreach (string k in kernels) src.AppendLine("[numthreads(1, 1, 1)]\nvoid " + k + " (uint3 id : SV_DispatchThreadID) { }\n");
            File.WriteAllText(compute, src.ToString());
            File.WriteAllText(compute + ".meta",
                "fileFormatVersion: 2\nguid: " + guid + "\nComputeShaderImporter:\n  externalObjects: {}\n  currentAPIMask: 4\n  preprocessorOverride: 0\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n");
            File.Delete(file);
            File.Delete(meta);
            guids.Add(guid);
            report.AppendLine("STUB: " + rel + " -> " + name + ".compute  kernels: " + string.Join(", ", kernels));
        }

        if (guids.Count > 0)
        {
            var pattern = new Regex(@"fileID: 7200000, guid: (" + string.Join("|", guids) + @"), type: 2");
            string[] exts = { ".asset", ".prefab", ".unity", ".mat", ".controller", ".playable" };
            foreach (string file in Directory.GetFiles(assets, "*.*", SearchOption.AllDirectories))
            {
                if (!exts.Contains(Path.GetExtension(file).ToLowerInvariant())) continue;
                string text = File.ReadAllText(file);
                if (!pattern.IsMatch(text)) continue;
                int count = pattern.Matches(text).Count;
                string rel = file.Substring(root.Length + 1);
                string bak = Path.Combine(backup, rel);
                Directory.CreateDirectory(Path.GetDirectoryName(bak));
                File.Copy(file, bak, true);
                File.WriteAllText(file, pattern.Replace(text, "fileID: 7200000, guid: $1, type: 3"));
                report.AppendLine("REF: " + rel + " (" + count + " reference(s) updated)");
            }
        }

        report.Insert(0, "Replaced " + guids.Count + " compute shader(s). Backups in " + backup + "\n");
        File.WriteAllText(Path.Combine(root, "compute-stub-report.txt"), report.ToString());
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        Debug.Log("Compute shader stubs done: " + guids.Count + " replaced. See compute-stub-report.txt");
    }
}

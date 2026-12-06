// Temporary diagnostic (safe to delete): Tools > Report Convex Colliders
// Lists every convex MeshCollider in the loaded scenes (active or not) and writes convex-runtime-report.txt in the project folder.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ConvexColliderReport
{
    [MenuItem("Tools/Report Convex Colliders")]
    private static void Report()
    {
        var sb = new StringBuilder();
        var all = Resources.FindObjectsOfTypeAll<MeshCollider>()
            .Where(c => c != null && c.gameObject.scene.IsValid() && c.convex);
        foreach (var c in all)
        {
            Mesh m = c.sharedMesh;
            string path = c.transform.name;
            for (Transform t = c.transform.parent; t != null; t = t.parent) path = t.name + "/" + path;
            Rigidbody rb = c.attachedRigidbody;
            sb.AppendLine(string.Format("{0} | scene={1} | mesh={2} | tris={3} | asset={4} | active={5} | rigidbody={6}",
                path, c.gameObject.scene.name, m != null ? m.name : "(none)",
                m != null && m.isReadable ? (m.triangles.Length / 3).ToString() : "?",
                m != null ? AssetDatabase.GetAssetPath(m) : "",
                c.gameObject.activeInHierarchy,
                rb != null ? (rb.isKinematic ? "kinematic" : "dynamic") : "none"));
        }
        string file = Path.Combine(Path.GetDirectoryName(Application.dataPath), "convex-runtime-report.txt");
        File.WriteAllText(file, sb.ToString());
        Debug.Log("Convex collider report written: " + file);
    }
}

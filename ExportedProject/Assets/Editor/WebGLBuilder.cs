// Tools > Build WebGL and Open in Browser
// Applies browser-safe WebGL settings, builds to <project>/Builds/WebGL, then Build And Run
// starts Unity's local web server and opens the default browser. Writes webgl-build-report.txt.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class WebGLBuilder
{
    [MenuItem("Tools/Build WebGL and Open in Browser")]
    private static void BuildAndRun()
    {
        // The project uses Linear color, which needs WebGL 2 only (no WebGL 1 fallback).
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.dataCaching = true; // browser keeps the downloaded data for faster reloads
        // Steam's native library can't exist in a browser; let the linker leave those functions unresolved
        // (SteamManager never calls them on WebGL).
        string args = PlayerSettings.WebGL.emscriptenArgs ?? "";
        if (!args.Contains("ERROR_ON_UNDEFINED_SYMBOLS"))
        {
            PlayerSettings.WebGL.emscriptenArgs = (args + " -s ERROR_ON_UNDEFINED_SYMBOLS=0").Trim();
        }

        // Use Unity's bundled Emscripten: a separate emsdk on this PC (EMSDK env var) can't be launched by this Unity.
        foreach (string v in new[] { "EMSDK", "EM_CONFIG", "EM_CACHE", "EMSDK_NODE", "EMSDK_PYTHON", "EMSCRIPTEN", "EMSCRIPTEN_ROOT" })
        {
            System.Environment.SetEnvironmentVariable(v, null);
        }

        string root = Path.GetDirectoryName(Application.dataPath);
        string outDir = Path.Combine(root, "Builds", "WebGL");
        string reportPath = Path.Combine(root, "webgl-build-report.txt");
        File.WriteAllText(reportPath, "BUILDING... started " + System.DateTime.Now + "\n");

        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.AutoRunPlayer
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);

        var sb = new StringBuilder();
        sb.AppendLine("RESULT: " + report.summary.result);
        sb.AppendLine("Time: " + report.summary.totalTime + "   Size: " + (report.summary.totalSize / (1024 * 1024)) + " MB");
        sb.AppendLine("Errors: " + report.summary.totalErrors + "   Warnings: " + report.summary.totalWarnings);
        sb.AppendLine("Output: " + outDir);
        foreach (BuildStep step in report.steps)
        {
            foreach (BuildStepMessage m in step.messages)
            {
                if (m.type == LogType.Error || m.type == LogType.Exception)
                {
                    sb.AppendLine("[" + step.name + "] " + m.type + ": " + m.content);
                }
            }
        }
        File.WriteAllText(reportPath, sb.ToString());
        Debug.Log("WebGL build finished: " + report.summary.result + " (report: " + reportPath + ")");
    }
}

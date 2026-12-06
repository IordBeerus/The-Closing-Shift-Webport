// Tools > Export Console: writes every entry currently in the Console (type, text, source) to console-export.txt.
using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ConsoleExporter
{
    private const int ErrorMask = 1 | 2 | 16 | 64 | 256 | 2048 | 131072 | 1048576 | 2097152;
    private const int WarningMask = 128 | 512 | 4096;

    [MenuItem("Tools/Export Console")]
    private static void Export()
    {
        Assembly editor = typeof(Editor).Assembly;
        Type entries = editor.GetType("UnityEditor.LogEntries");
        Type entryType = editor.GetType("UnityEditor.LogEntry");
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        object entry = Activator.CreateInstance(entryType);
        FieldInfo msgField = entryType.GetField("message") ?? entryType.GetField("condition");
        FieldInfo modeField = entryType.GetField("mode");
        FieldInfo fileField = entryType.GetField("file");
        FieldInfo lineField = entryType.GetField("line");

        var sb = new StringBuilder();
        int errors = 0, warnings = 0, logs = 0;
        entries.GetMethod("StartGettingEntries", S).Invoke(null, null);
        try
        {
            int count = (int)entries.GetMethod("GetCount", S).Invoke(null, null);
            MethodInfo get = entries.GetMethod("GetEntryInternal", S);
            for (int i = 0; i < count; i++)
            {
                get.Invoke(null, new object[] { i, entry });
                int mode = (int)modeField.GetValue(entry);
                string kind = (mode & ErrorMask) != 0 ? "ERROR" : (mode & WarningMask) != 0 ? "WARNING" : "LOG";
                if (kind == "ERROR") errors++; else if (kind == "WARNING") warnings++; else logs++;
                string msg = ((string)msgField.GetValue(entry) ?? "").Replace("\r", "");
                string first = msg.Split('\n')[0];
                sb.AppendLine(kind + " | mode=" + mode + " | " + fileField.GetValue(entry) + ":" + lineField.GetValue(entry) + " | " + first);
            }
        }
        finally
        {
            entries.GetMethod("EndGettingEntries", S).Invoke(null, null);
        }
        sb.Insert(0, "Errors: " + errors + "  Warnings: " + warnings + "  Logs: " + logs + "\n");
        string path = Path.Combine(Path.GetDirectoryName(Application.dataPath), "console-export.txt");
        File.WriteAllText(path, sb.ToString());
        Debug.Log("Console exported to " + path);
    }
}

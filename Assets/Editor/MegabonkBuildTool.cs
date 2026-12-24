using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class MegabonkBuildTool
{
    public static void AuditScenes()
    {
        int totalMissing = 0;
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            int sceneMissing = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                sceneMissing += CountMissingRecursive(root, s.path);
            }
            Debug.Log($"[AuditScenes] {s.path}: roots={scene.rootCount}, missingScripts={sceneMissing}");
            totalMissing += sceneMissing;
        }
        Debug.Log($"[AuditScenes] TOTAL missing scripts across all build scenes: {totalMissing}");
    }

    private static int CountMissingRecursive(GameObject go, string scenePath)
    {
        int missing = 0;
        var comps = go.GetComponents<Component>();
        for (int i = 0; i < comps.Length; i++)
        {
            if (comps[i] == null)
            {
                missing++;
                if (missing <= 10)
                    Debug.LogWarning($"[AuditScenes] Missing script on {scenePath}::{GetPath(go.transform)} (slot {i})");
            }
        }
        foreach (Transform child in go.transform)
            missing += CountMissingRecursive(child.gameObject, scenePath);
        return missing;
    }

    private static string GetPath(Transform t)
    {
        return t.parent == null ? t.name : GetPath(t.parent) + "/" + t.name;
    }

    public static void BuildLinuxStandalone()
    {
        AuditScenes();
        string outDir = "/home/aj/megabonk-work/build-linux";
        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, "Megabonk.x86_64");

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(opts);
        Debug.Log($"[BuildLinuxStandalone] Result={report.summary.result} Errors={report.summary.totalErrors} Warnings={report.summary.totalWarnings} Size={report.summary.totalSize} Time={report.summary.totalTime}");
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}

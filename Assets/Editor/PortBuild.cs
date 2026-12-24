using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Build-time helper for the web port.
/// The watermark is authored directly into MainMenu.unity as ordinary scene
/// objects (Canvas + legacy UI Text), so there is no runtime script involved.
/// </summary>
public static class PortBuild
{
    public const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    public const string WatermarkRootName = "PortWatermark";
    private const string TitleText = "port by aj";
    private const string SiteText = "pydra.dev";

    [MenuItem("Port/Add Watermark To MainMenu")]
    public static void AddWatermark()
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(MainMenuScenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            throw new Exception("Could not open " + MainMenuScenePath);
        }

        GameObject existing = GameObject.Find(WatermarkRootName);
        if (existing != null)
        {
            UnityEngine.Object.DestroyImmediate(existing);
        }

        Font font = LoadBuiltinFont();
        if (font == null)
        {
            throw new Exception("No built-in font available for the watermark");
        }

        // Screen-space overlay canvas with a scaler so the watermark keeps its
        // proportions at any resolution.
        GameObject canvasGo = new GameObject(WatermarkRootName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasGo.transform.SetParent(null, false);
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        canvas.pixelPerfect = false;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1f;
        scaler.referencePixelsPerUnit = 100f;

        // Bottom-right anchored container.
        GameObject boxGo = NewUiObject("PortWatermarkBox", canvasGo.transform);
        RectTransform box = (RectTransform)boxGo.transform;
        box.anchorMin = new Vector2(1f, 0f);
        box.anchorMax = new Vector2(1f, 0f);
        box.pivot = new Vector2(1f, 0f);
        box.anchoredPosition = new Vector2(-28f, 20f);
        box.sizeDelta = new Vector2(460f, 82f);

        CreateText(box, "PortWatermarkTitle", TitleText, font, 38, FontStyle.Bold, new Color(1f, 1f, 1f, 0.94f), 2f, 0f, 46f);
        CreateText(box, "PortWatermarkSite", SiteText, font, 21, FontStyle.Normal, new Color(1f, 1f, 1f, 0.82f), 1.5f, -46f, 30f);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, MainMenuScenePath))
        {
            throw new Exception("Failed to save " + MainMenuScenePath);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("PORT_WATERMARK_OK: added '" + TitleText + "' / '" + SiteText + "' to " + MainMenuScenePath + " using font " + font.name);
    }

    private static Font LoadBuiltinFont()
    {
        string[] names = { "LegacyRuntime.ttf", "Arial.ttf" };
        for (int i = 0; i < names.Length; i++)
        {
            try
            {
                Font f = Resources.GetBuiltinResource<Font>(names[i]);
                if (f != null)
                {
                    return f;
                }
            }
            catch (Exception)
            {
            }
        }
        return null;
    }

    private static GameObject NewUiObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.layer = 5; // UI
        return go;
    }

    private static void CreateText(RectTransform parent, string name, string text, Font font, int fontSize, FontStyle style, Color color, float shadowDistance, float topOffset, float height)
    {
        GameObject go = NewUiObject(name, parent);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(0f, topOffset);
        rect.sizeDelta = new Vector2(0f, height);

        Text t = go.AddComponent<Text>();
        t.font = font;
        t.fontSize = fontSize;
        t.fontStyle = style;
        t.color = color;
        t.alignment = TextAnchor.UpperRight;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        t.supportRichText = false;
        t.text = text;

        Shadow shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
        shadow.effectDistance = new Vector2(shadowDistance, -shadowDistance);
        shadow.useGraphicAlpha = true;
    }

    [MenuItem("Port/Build WebGL")]
    public static void BuildWebGL()
    {
        AddWatermark();

        string outDir = Environment.GetEnvironmentVariable("PORT_WEBGL_OUT");
        if (string.IsNullOrEmpty(outDir))
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "WebGLBuild"));
        }
        Directory.CreateDirectory(outDir);

        List<string> scenePaths = new List<string>();
        EditorBuildSettingsScene[] enabledScenes = EditorBuildSettings.scenes;
        for (int i = 0; i < enabledScenes.Length; i++)
        {
            if (enabledScenes[i].enabled)
            {
                scenePaths.Add(enabledScenes[i].path);
            }
        }
        if (scenePaths.Count == 0)
        {
            scenePaths.Add(MainMenuScenePath);
        }

        Debug.Log("PORT_BUILD_START: out=" + outDir + " scenes=" + string.Join(",", scenePaths.ToArray()));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths.ToArray(),
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log("PORT_BUILD_RESULT: result=" + summary.result
            + " errors=" + summary.totalErrors
            + " warnings=" + summary.totalWarnings
            + " size=" + summary.totalSize
            + " time=" + summary.totalTime);

        if (summary.result != BuildResult.Succeeded)
        {
            throw new Exception("WebGL build did not succeed: " + summary.result + " errors=" + summary.totalErrors);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;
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
    // Bottom-right offset (reference 1920x1080). Kept above the game's own
    // lower-right version label so the two never overlap.
    private static readonly Vector2 WatermarkOffset = new Vector2(-28f, 58f);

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
            Transform existingBox = existing.transform.Find("PortWatermarkBox");
            RectTransform existingRect = existingBox as RectTransform;
            if (existingRect != null && existingRect.anchoredPosition != WatermarkOffset)
            {
                existingRect.anchoredPosition = WatermarkOffset;
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene, MainMenuScenePath))
                {
                    throw new Exception("Failed to save " + MainMenuScenePath);
                }
                AssetDatabase.SaveAssets();
                Debug.Log("PORT_WATERMARK_OK: repositioned '" + TitleText + "' / '" + SiteText + "' in " + MainMenuScenePath);
            }
            else
            {
                Debug.Log("PORT_WATERMARK_OK: '" + TitleText + "' / '" + SiteText + "' already present in " + MainMenuScenePath);
            }
            return;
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
        box.anchoredPosition = WatermarkOffset;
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

    /// <summary>
    /// The recovered project contains the shared table data, locale tables and
    /// their .meta bundle names, but not the StringTableCollection assets that
    /// tie them together. Recreate any missing collection assets from the loose
    /// tables so Localization can register every table with Addressables.
    /// </summary>
    private static void EnsureLocalizationCollections()
    {
        HashSet<string> existingCollections = new HashSet<string>();
        foreach (string guid in AssetDatabase.FindAssets("t:StringTableCollection"))
        {
            StringTableCollection collection = AssetDatabase.LoadAssetAtPath<StringTableCollection>(AssetDatabase.GUIDToAssetPath(guid));
            if (collection == null || collection.SharedData == null) continue;
            string sharedGuid;
            if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(collection.SharedData, out sharedGuid, out long _))
            {
                existingCollections.Add(sharedGuid);
            }
        }

        Dictionary<string, SharedTableData> sharedDataByGuid = new Dictionary<string, SharedTableData>();
        foreach (string guid in AssetDatabase.FindAssets("t:SharedTableData"))
        {
            SharedTableData shared = AssetDatabase.LoadAssetAtPath<SharedTableData>(AssetDatabase.GUIDToAssetPath(guid));
            if (shared != null) sharedDataByGuid[guid] = shared;
        }

        Dictionary<string, List<StringTable>> tablesBySharedGuid = new Dictionary<string, List<StringTable>>();
        foreach (string guid in AssetDatabase.FindAssets("t:StringTable"))
        {
            StringTable table = AssetDatabase.LoadAssetAtPath<StringTable>(AssetDatabase.GUIDToAssetPath(guid));
            if (table == null || table.SharedData == null) continue;
            string sharedGuid;
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(table.SharedData, out sharedGuid, out long _)) continue;
            if (!tablesBySharedGuid.ContainsKey(sharedGuid))
            {
                tablesBySharedGuid[sharedGuid] = new List<StringTable>();
            }
            tablesBySharedGuid[sharedGuid].Add(table);
        }

        System.Reflection.PropertyInfo sharedProperty = typeof(LocalizationTableCollection).GetProperty(
            "SharedData",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

        int created = 0;
        foreach (KeyValuePair<string, List<StringTable>> pair in tablesBySharedGuid)
        {
            if (existingCollections.Contains(pair.Key)) continue;

            SharedTableData shared;
            if (!sharedDataByGuid.TryGetValue(pair.Key, out shared) || shared == null) continue;

            StringTableCollection collection = ScriptableObject.CreateInstance<StringTableCollection>();
            collection.name = shared.TableCollectionName;
            sharedProperty.SetValue(collection, shared, null);

            string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(shared)).Replace('\\', '/');
            string assetPath = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + shared.TableCollectionName + ".asset");
            AssetDatabase.CreateAsset(collection, assetPath);

            foreach (StringTable table in pair.Value)
            {
                if (table.SharedData != shared) continue;
                collection.AddTable(table, false, false);
            }
            collection.RefreshAddressables(false);
            EditorUtility.SetDirty(collection);
            created++;
        }

        if (created > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log("PORT_BUILD_LOCALIZATION_COLLECTIONS: created=" + created);
        }
    }

    [MenuItem("Port/Build WebGL")]
    public static void BuildWebGL()
    {
        AddWatermark();

        // The WebGL target needs to be active before Addressables resolves its
        // [BuildTarget] profile variable and before the player build starts.
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            Debug.Log("PORT_BUILD_SWITCH_TARGET: " + EditorUserBuildSettings.activeBuildTarget + " -> WebGL");
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                throw new Exception("Failed to switch active build target to WebGL");
            }
        }
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            throw new Exception("Active build target is not WebGL: " + EditorUserBuildSettings.activeBuildTarget);
        }

        // Unity's WebGL postprocessor indexes the template name by splitting on
        // ':' and crashes with IndexOutOfRangeException if the template is empty.
        if (string.IsNullOrEmpty(PlayerSettings.WebGL.template))
        {
            PlayerSettings.WebGL.template = "APPLICATION:Default";
            AssetDatabase.SaveAssets();
        }

        // Uncompressed output loads from any plain static file server without
        // needing custom Content-Encoding headers.
        if (PlayerSettings.WebGL.compressionFormat != WebGLCompressionFormat.Disabled)
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            AssetDatabase.SaveAssets();
        }

        // Addressables is configured as "Do not build with player", so build
        // the WebGL localization catalog/bundles explicitly; BuildPipeline then
        // copies the fresh Library/com.unity.addressables/aa output into the build.
        UnityEditor.AddressableAssets.Settings.AddressableAssetSettings aaSettings =
            UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
        if (aaSettings != null)
        {
            // Recreate any missing StringTableCollection assets, then refresh
            // them so every localization table is in the Addressables catalog.
            EnsureLocalizationCollections();
            var stringTableCollections = LocalizationEditorSettings.GetStringTableCollections();
            int tableCount = 0;
            foreach (var collection in stringTableCollections)
            {
                collection.RefreshAddressables(false);
                tableCount += collection.Tables.Count;
            }
            AssetDatabase.SaveAssets();
            Debug.Log("PORT_BUILD_LOCALIZATION_AA: collections=" + stringTableCollections.Count
                + " tables=" + tableCount + " groups=" + aaSettings.groups.Count);

            UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.CleanPlayerContent();
            UnityEditor.AddressableAssets.Build.AddressablesPlayerBuildResult aaResult;
            UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.BuildPlayerContent(out aaResult);
            Debug.Log("PORT_BUILD_ADDRESSABLES: error='" + (aaResult != null ? aaResult.Error : "null")
                + "' locations=" + (aaResult != null ? aaResult.LocationCount : -1)
                + " duration=" + (aaResult != null ? aaResult.Duration : -1));
            if (aaResult == null || !string.IsNullOrEmpty(aaResult.Error))
            {
                throw new Exception("Addressables build failed: " + (aaResult != null ? aaResult.Error : "null result"));
            }
        }
        else
        {
            Debug.LogWarning("PORT_BUILD_ADDRESSABLES: AddressableAssetSettings not found; skipping Addressables build");
        }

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

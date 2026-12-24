using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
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
/// objects (Canvas + TextMeshProUGUI using the game's own button font), so
/// there is no runtime script involved.
/// </summary>
public static class PortBuild
{
    public const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    public const string WatermarkRootName = "PortWatermark";
    private const string TitleText = "port by aj";
    private const string SiteText = "pydra.dev";
    // Same TextMeshPro font + material the game uses for its menu buttons.
    private const string WatermarkFontPath = "Assets/MonoBehaviour/alagard SDF.asset";
    private const string WatermarkMaterialPath = "Assets/Material/alagard SDF Material.mat";
    // Bottom-right offset (reference 1920x1080). Kept above the game's own
    // lower-right version label so the two never overlap.
    private static readonly Vector2 WatermarkOffset = new Vector2(-28f, 58f);
    private static readonly Vector2 WatermarkShadowOffset = new Vector2(3f, -4f);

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
            // Rebuild the overlay so font/position updates always propagate.
            UnityEngine.Object.DestroyImmediate(existing);
        }

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(WatermarkFontPath);
        if (font == null)
        {
            throw new Exception("Watermark font not found at " + WatermarkFontPath);
        }
        Material fontMaterial = AssetDatabase.LoadAssetAtPath<Material>(WatermarkMaterialPath);
        if (fontMaterial == null)
        {
            fontMaterial = font.material;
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

        Color textColor = new Color(0.86f, 0.86f, 0.86f, 0.85f);
        CreateWatermarkText(box, "PortWatermarkTitle", TitleText, font, fontMaterial, 36f, textColor, 0f, 46f);
        CreateWatermarkText(box, "PortWatermarkSite", SiteText, font, fontMaterial, 24f, textColor, -48f, 34f);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, MainMenuScenePath))
        {
            throw new Exception("Failed to save " + MainMenuScenePath);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("PORT_WATERMARK_OK: added '" + TitleText + "' / '" + SiteText + "' to " + MainMenuScenePath + " using font " + font.name);
    }

    private static GameObject NewUiObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.layer = 5; // UI
        return go;
    }

    private static void CreateWatermarkText(RectTransform parent, string name, string text, TMP_FontAsset font, Material fontMaterial, float fontSize, Color color, float topOffset, float height)
    {
        // Drop shadow layer, drawn behind the main label.
        CreateTmpText(parent, name + "Shadow", text, font, fontMaterial, fontSize, new Color(0f, 0f, 0f, 0.85f), topOffset, height, WatermarkShadowOffset);
        // Main label, using the same alagard TMP font as the game's buttons
        // but at regular weight and a slightly muted white.
        CreateTmpText(parent, name, text, font, fontMaterial, fontSize, color, topOffset, height, Vector2.zero);
    }

    private static void CreateTmpText(RectTransform parent, string name, string text, TMP_FontAsset font, Material fontMaterial, float fontSize, Color color, float topOffset, float height, Vector2 offset)
    {
        GameObject go = NewUiObject(name, parent);
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(offset.x, topOffset + offset.y);
        rect.sizeDelta = new Vector2(0f, height);

        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.font = font;
        if (fontMaterial != null)
        {
            t.fontSharedMaterial = fontMaterial;
        }
        t.fontSize = fontSize;
        t.fontStyle = FontStyles.Normal;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopRight;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.richText = false;
        t.text = text;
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

        ApplyWebTemplate(outDir);
    }

    /// <summary>
    /// Replaces the Unity default template page with the project's responsive
    /// full-window page (dark background, capped 1280x720 render resolution,
    /// custom loading bar and fullscreen button).
    /// </summary>
    private static void ApplyWebTemplate(string outDir)
    {
        string templatePath = Path.Combine(Application.dataPath, "WebGLTemplates", "Port", "index.html");
        if (!File.Exists(templatePath))
        {
            throw new Exception("WebGL template not found at " + templatePath);
        }

        string buildDir = Path.Combine(outDir, "Build");
        string[] loaderFiles = Directory.GetFiles(buildDir, "*.loader.js");
        if (loaderFiles.Length == 0)
        {
            throw new Exception("No *.loader.js found in " + buildDir);
        }
        string loaderName = Path.GetFileName(loaderFiles[0]);
        string buildName = loaderName.Substring(0, loaderName.Length - ".loader.js".Length);

        string html = File.ReadAllText(templatePath).Replace("__BUILD_NAME__", buildName);
        File.WriteAllText(Path.Combine(outDir, "index.html"), html);
        Debug.Log("PORT_BUILD_TEMPLATE: wrote responsive index.html for build '" + buildName + "'");
    }
}

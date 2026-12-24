using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// WebGL port watermark. Automatically bootstraps itself after the first scene
/// loads and draws "port by aj" with "pydra.dev" underneath on the main menu.
/// Self-contained (IMGUI, default font) so it does not depend on any scene
/// object, prefab, TextMeshPro asset or reconstructed game code.
/// </summary>
public class PortWatermark : MonoBehaviour
{
	private const string Title = "port by aj";
	private const string Site = "pydra.dev";

	private static PortWatermark instance;

	private GUIStyle titleStyle;
	private GUIStyle siteStyle;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Bootstrap()
	{
		if (instance != null)
		{
			return;
		}
		GameObject go = new GameObject("PortWatermark");
		Object.DontDestroyOnLoad(go);
		instance = go.AddComponent<PortWatermark>();
	}

	private void EnsureStyles()
	{
		if (titleStyle != null)
		{
			return;
		}
		titleStyle = new GUIStyle(GUI.skin.label);
		titleStyle.alignment = TextAnchor.LowerRight;
		titleStyle.fontStyle = FontStyle.Bold;
		titleStyle.wordWrap = false;
		titleStyle.richText = false;

		siteStyle = new GUIStyle(GUI.skin.label);
		siteStyle.alignment = TextAnchor.UpperRight;
		siteStyle.fontStyle = FontStyle.Normal;
		siteStyle.wordWrap = false;
		siteStyle.richText = false;
	}

	private void OnGUI()
	{
		if (Event.current == null || Event.current.type != EventType.Repaint)
		{
			return;
		}
		Scene scene = SceneManager.GetActiveScene();
		if (!scene.IsValid() || scene.name != "MainMenu")
		{
			return;
		}
		EnsureStyles();

		float scale = Mathf.Clamp(Screen.height / 1080f, 0.5f, 4f);
		titleStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(34f * scale));
		siteStyle.fontSize = Mathf.Max(10, Mathf.RoundToInt(20f * scale));

		float titleHeight = titleStyle.fontSize * 1.25f;
		float siteHeight = siteStyle.fontSize * 1.35f;
		float padding = 22f * scale;
		float width = Mathf.Max(360f * scale, 600f * scale);

		Rect titleRect = new Rect(Screen.width - width - padding, Screen.height - titleHeight - siteHeight - padding, width, titleHeight);
		Rect siteRect = new Rect(titleRect.x, titleRect.yMax, width, siteHeight);

		Color oldColor = GUI.color;

		// soft drop shadow so the watermark stays readable over any background
		float shadowOffset = Mathf.Max(1f, 2f * scale);
		GUI.color = new Color(0f, 0f, 0f, 0.65f);
		DrawShadowed(titleRect, Title, titleStyle, shadowOffset);
		DrawShadowed(siteRect, Site, siteStyle, shadowOffset);

		GUI.color = new Color(1f, 1f, 1f, 0.88f);
		GUI.Label(titleRect, Title, titleStyle);
		GUI.color = new Color(1f, 1f, 1f, 0.72f);
		GUI.Label(siteRect, Site, siteStyle);

		GUI.color = oldColor;
	}

	private static void DrawShadowed(Rect rect, string text, GUIStyle style, float offset)
	{
		GUI.Label(new Rect(rect.x + offset, rect.y + offset, rect.width, rect.height), text, style);
	}
}

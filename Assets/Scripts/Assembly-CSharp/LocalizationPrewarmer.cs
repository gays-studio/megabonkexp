using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

public class LocalizationPrewarmer : MonoBehaviour
{
	[Header("Font Assets per script group")]
	public TMP_FontAsset mainFont;

	public TMP_FontAsset notoDefault;

	public TMP_FontAsset notoJp;

	public TMP_FontAsset notoKo;

	public TMP_FontAsset notoSc;

	public TMP_FontAsset notoTc;

	public TMP_FontAsset notoTh;

	public List<string> tableNamesToPreload = new List<string>();

	private void Start()
	{
		OnLocaleChanged(LocalizationSettings.SelectedLocale);
		LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
	}

	private void OnDestroy()
	{
		LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged(Locale locale)
	{
		TMP_FontAsset fontAsset = GetFontAsset(locale);
		if (fontAsset == null)
		{
			Debug.LogError("Font asset is null, can't prewarm...");
		}
		else
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			StartCoroutine(PrewarmFontAssetAsync(fontAsset, locale));
#else
			PrewarmFontAsset(fontAsset, locale);
#endif
		}
	}

#if UNITY_WEBGL && !UNITY_EDITOR
	private IEnumerator PrewarmFontAssetAsync(TMP_FontAsset fontAsset, Locale locale)
	{
		HashSet<char> hashSet = new HashSet<char>();
		foreach (string item in tableNamesToPreload)
		{
			var handle = LocalizationSettings.StringDatabase.GetTableAsync(item, locale);
			yield return handle;
			StringTable table = handle.Result;
			if (table == null)
			{
				continue;
			}
			foreach (StringTableEntry value in table.Values)
			{
				if (value != null && !string.IsNullOrEmpty(value.LocalizedValue))
				{
					foreach (char item2 in value.LocalizedValue)
					{
						hashSet.Add(item2);
					}
				}
			}
		}
		if (GetFontAsset(LocalizationSettings.SelectedLocale) != fontAsset)
		{
			yield break;
		}
		string characters = new string(new List<char>(hashSet).ToArray());
		fontAsset.TryAddCharacters(characters, out var _);
		MyLogger.LogInBuild("[FontPrewarm] Prewarmed " + hashSet.Count + " characters for " + locale.Identifier.Code);
		SortFallbacks(fontAsset);
	}
#endif

	public void PrewarmFontAsset(TMP_FontAsset fontAsset, Locale locale)
	{
		HashSet<char> hashSet = new HashSet<char>();
		foreach (string item in tableNamesToPreload)
		{
			StringTable table = LocalizationSettings.StringDatabase.GetTable(item, locale);
			if (table == null)
			{
				continue;
			}
			foreach (StringTableEntry value in table.Values)
			{
				if (value != null && !string.IsNullOrEmpty(value.LocalizedValue))
				{
					string localizedValue = value.LocalizedValue;
					foreach (char item2 in localizedValue)
					{
						hashSet.Add(item2);
					}
				}
			}
		}
		string characters = new string(new List<char>(hashSet).ToArray());
		fontAsset.TryAddCharacters(characters, out var _);
		MyLogger.LogInBuild($"[FontPrewarm] Prewarmed {hashSet.Count} characters for {locale.Identifier.Code}");
		SortFallbacks(fontAsset);
	}

	private void SortFallbacks(TMP_FontAsset fontAsset)
	{
		// Only chain fonts that are actually loaded. The CJK/Thai SDF atlases
		// live in Resources and are loaded lazily for the active locale, so we
		// must not keep cross-links in their serialized fallback tables (that
		// would pull every language atlas into memory at startup).
		TMP_FontAsset[] loadedFonts = new TMP_FontAsset[] { mainFont, notoDefault, notoJp, notoKo, notoSc, notoTc, notoTh };
		for (int i = 0; i < loadedFonts.Length; i++)
		{
			if (loadedFonts[i] != null)
			{
				loadedFonts[i].fallbackFontAssetTable = new List<TMP_FontAsset>();
			}
		}
		List<TMP_FontAsset> list = new List<TMP_FontAsset>();
		if (fontAsset != null)
		{
			list.Add(fontAsset);
		}
		if (notoDefault != null && notoDefault != fontAsset)
		{
			list.Add(notoDefault);
		}
		if (list.Count == 0)
		{
			return;
		}
		if (mainFont != null)
		{
			mainFont.fallbackFontAssetTable = new List<TMP_FontAsset> { list[0] };
		}
		for (int j = 0; j < list.Count - 1; j++)
		{
			list[j].fallbackFontAssetTable = new List<TMP_FontAsset> { list[j + 1] };
		}
	}

	private TMP_FontAsset LoadPortFont(ref TMP_FontAsset cache, string resourceName)
	{
		if (cache == null)
		{
			cache = Resources.Load<TMP_FontAsset>("PortFonts/" + resourceName);
			if (cache == null)
			{
				Debug.LogError("Port font missing from Resources: " + resourceName);
			}
		}
		return cache;
	}

	private TMP_FontAsset GetFontAsset(Locale locale)
	{
		string text = locale.Identifier.Code.ToLower();
		if (text.StartsWith("ja"))
		{
			return LoadPortFont(ref notoJp, "NotoSansJP-Bold SDF");
		}
		if (text.StartsWith("ko"))
		{
			return LoadPortFont(ref notoKo, "NotoSansKR-Bold SDF");
		}
		if (text.StartsWith("zh-hans") || text == "zh-cn")
		{
			return LoadPortFont(ref notoSc, "NotoSansSC-Bold SDF");
		}
		if (text.StartsWith("zh-hant") || text == "zh-tw" || text == "zh-hk")
		{
			return LoadPortFont(ref notoTc, "NotoSansTC-Bold SDF");
		}
		if (text.StartsWith("th"))
		{
			return LoadPortFont(ref notoTh, "NotoSansThai_Condensed-Bold SDF");
		}
		return notoDefault;
	}
}

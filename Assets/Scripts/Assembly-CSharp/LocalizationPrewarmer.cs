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
		List<TMP_FontAsset> list = new List<TMP_FontAsset> { notoDefault, notoJp, notoKo, notoSc, notoTc, notoTh };
		list.Remove(fontAsset);
		list.Insert(0, fontAsset);
		mainFont.fallbackFontAssetTable = new List<TMP_FontAsset> { list[0] };
		for (int i = 0; i < list.Count - 1; i++)
		{
			list[i].fallbackFontAssetTable = new List<TMP_FontAsset> { list[i + 1] };
		}
	}

	private TMP_FontAsset GetFontAsset(Locale locale)
	{
		string text = locale.Identifier.Code.ToLower();
		if (text.StartsWith("ja"))
		{
			return notoJp;
		}
		if (text.StartsWith("ko"))
		{
			return notoKo;
		}
		if (text.StartsWith("zh-hans") || text == "zh-cn")
		{
			return notoSc;
		}
		if (text.StartsWith("zh-hant") || text == "zh-tw" || text == "zh-hk")
		{
			return notoTc;
		}
		if (text.StartsWith("th"))
		{
			return notoTh;
		}
		return notoDefault;
	}
}

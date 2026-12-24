using System;
using System.Collections;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LanguageStartup : MonoBehaviour
{
	private void Awake()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(OnSavesLoaded));
		if (SaveManager.loaded)
		{
			OnSavesLoaded();
		}
	}

	private void OnDestroy()
	{
		SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(OnSavesLoaded));
	}

	private void OnSavesLoaded()
	{
		if (SaveManager.Instance.config.hasSelectedLanguage)
		{
			CheckSteamLanguage();
			return;
		}
		SaveManager.Instance.config.hasSelectedLanguage = true;
		StartCoroutine(SetLanguageCoroutine());
	}

	private IEnumerator SetLanguageCoroutine()
	{
		yield return LocalizationSettings.InitializationOperation;
		SetSystemLanguage();
	}

	private static void CheckSteamLanguage()
	{
		if (!SteamManager.IsInitialized())
		{
			MyLogger.LogError("Trying to check Steam language when Steam is not initialized..");
			return;
		}
		string text = MapSteamLangToLocale(SteamApps.GetCurrentGameLanguage().ToLowerInvariant());
		if (string.IsNullOrEmpty(text))
		{
			MyLogger.LogError("ERROR. Steam Language " + SteamApps.GetCurrentGameLanguage() + " has no mapping");
		}
		if (SaveManager.Instance.config.otherSettings.lastSteamLanguage != text)
		{
			SetLocale(text);
			SaveManager.Instance.config.otherSettings.lastSteamLanguage = text;
		}
	}

	public static void SetSystemLanguage()
	{
		string text = null;
		if (SteamManager.IsInitialized())
		{
			text = MapSteamLangToLocale(SteamApps.GetCurrentGameLanguage().ToLowerInvariant());
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError("ERROR. Steam Language " + SteamApps.GetCurrentGameLanguage() + " has no mapping");
			}
			SaveManager.Instance.config.otherSettings.lastSteamLanguage = text;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = MapSystemLangToLocale(Application.systemLanguage);
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError("ERROR. OS Language " + SteamApps.GetCurrentGameLanguage() + " has no mapping");
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			SetLocale(text);
		}
	}

	private static void SetLocale(string loc)
	{
		Locale locale = LocalizationSettings.AvailableLocales.GetLocale(loc);
		if (locale != null)
		{
			LocalizationSettings.SelectedLocale = locale;
			int language = LocalizationSettings.AvailableLocales.Locales.FindIndex((Locale l) => l.Identifier.Code == loc);
			SaveManager.Instance.config.cfGameSettings.language = language;
		}
		else
		{
			Debug.LogError("Locale not found for code '" + loc + "'");
		}
	}

	private static string MapSteamLangToLocale(string steamLang)
	{
		switch (steamLang)
		{
		case "english":
			return "en";
		case "french":
			return "fr";
		case "german":
			return "de";
		case "spanish":
			return "es";
		case "latam":
			return "es-419";
		case "italian":
			return "it";
		case "japanese":
			return "ja";
		case "koreana":
		case "korean":
			return "ko";
		case "polish":
			return "pl";
		case "portuguese":
		case "brazilian":
			return "pt";
		case "russian":
			return "ru";
		case "thai":
			return "th";
		case "turkish":
			return "tr";
		case "ukrainian":
			return "uk";
		case "czech":
			return "cs";
		case "schinese":
			return "zh-Hans";
		case "tchinese":
			return "zh-Hant";
		default:
			return null;
		}
	}

	private static string MapSystemLangToLocale(SystemLanguage lang)
	{
		switch (lang)
		{
		case SystemLanguage.Czech:
			return "cs";
		case SystemLanguage.French:
			return "fr";
		case SystemLanguage.German:
			return "de";
		case SystemLanguage.Italian:
			return "it";
		case SystemLanguage.Japanese:
			return "ja";
		case SystemLanguage.Korean:
			return "ko";
		case SystemLanguage.Polish:
			return "pl";
		case SystemLanguage.Portuguese:
			return "pt";
		case SystemLanguage.Russian:
			return "ru";
		case SystemLanguage.Spanish:
			return "es";
		case SystemLanguage.Thai:
			return "th";
		case SystemLanguage.Turkish:
			return "tr";
		case SystemLanguage.Ukrainian:
			return "uk";
		case SystemLanguage.ChineseSimplified:
			return "zh-Hans";
		case SystemLanguage.ChineseTraditional:
			return "zh-Hant";
		default:
			return "en";
		}
	}
}

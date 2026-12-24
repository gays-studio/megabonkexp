using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Progression;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace Assets.Scripts.UI.Localization
{
	public class LocalizationUtility
	{
		public static bool IsEnglish()
		{
			return LocalizationSettings.SelectedLocale.Identifier.Code == "en";
		}

		private static StringTable GetTable(string table)
		{
#if UNITY_WEBGL && !UNITY_EDITOR
			// WebGL cannot wait synchronously for Addressables; request the table
			// asynchronously and use it as soon as it is available.
			var handle = LocalizationSettings.StringDatabase.GetTableAsync(table, null);
			if (handle.IsDone)
			{
				return handle.Result;
			}
			return null;
#else
			return LocalizationSettings.StringDatabase.GetTable(table, null);
#endif
		}

		public static string GetLocalizedString(string table, string key, string defaultEnglishString, bool useEnglishDefaultIfAvailable = true)
		{
			if (IsEnglish() && useEnglishDefaultIfAvailable)
			{
				return defaultEnglishString;
			}
			string text = GetTable(table)?.GetEntry(key)?.LocalizedValue;
			if (text == null)
			{
				return defaultEnglishString;
			}
			return text;
		}

		public static string GetLocalizedString(string table, string key)
		{
			return GetTable(table)?.GetEntry(key)?.LocalizedValue ?? ("Missing localization for " + table + "." + key);
		}

		public static string GetLocalizedString(string table, string key, Dictionary<string, string> smartStrings)
		{
			return GetTable(table)?.GetEntry(key)?.GetLocalizedString(new object[1] { smartStrings }) ?? ("Missing localization for " + table + "." + key);
		}

		public static string GetLocalizedDamageSource(string source)
		{
			if (Enum.TryParse<EWeapon>(source, out var result))
			{
				return DataManager.Instance.GetWeapon(result).GetName();
			}
			if (Enum.TryParse<EItem>(source, out var result2))
			{
				return DataManager.Instance.GetItem(result2).GetName();
			}
			if (source == "Unkown")
			{
				return "-";
			}
			return GetLocalizedString("DamageSources", source);
		}

		public static bool HasLocalizedString(string table, string key)
		{
			StringTable table2 = GetTable(table);
			StringTableEntry stringTableEntry = table2?.GetEntry(key);
			if (table2 == null || stringTableEntry == null)
			{
				return false;
			}
			return !string.IsNullOrEmpty(stringTableEntry.LocalizedValue);
		}

		public static LocalizedString GetLocalizedStringReference(string table, string key)
		{
			return new LocalizedString
			{
				TableReference = table,
				TableEntryReference = key
			};
		}

		public static string GetStatName(EStat stat)
		{
			return GetTable("Stats")?.GetEntry(stat.ToString() + "_NAME")?.LocalizedValue ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatName";
		}

		public static string GetStatDesc(EStat stat)
		{
			StringTableEntry stringTableEntry = GetTable("Stats")?.GetEntry(stat.ToString() + "_DESC");
			if (stringTableEntry == null)
			{
				return GetStatName(stat);
			}
			return stringTableEntry.LocalizedValue ?? "LOCALIZATION ERROR in LocalizationUtility.GetStatDesc";
		}

		public static string GetCharacterName(ECharacter character)
		{
			return DataManager.Instance.GetCharacterData(character).GetName();
		}

		public static string GetEnemyName(EEnemy enemy)
		{
			return GetLocalizedString("Enemies", enemy.ToString());
		}

		public static string GetRarity(ERarity rarity)
		{
			return GetLocalizedString("Rarities", rarity.ToString());
		}

		public static string GetRarity(EItemRarity rarity)
		{
			return GetLocalizedString("Rarities", rarity.ToString());
		}

		public static string GetAchievementType(EAchievementType achievementType)
		{
			return GetLocalizedStringReference("QuestsUi", achievementType.ToString()).GetLocalizedString();
		}

		public static string GetLanguageName(Locale locale)
		{
			return GetLanguageName(locale.Identifier.Code);
		}

		public static string GetLanguageName(string code)
		{
			switch (code)
			{
			case "es-419":
				return "Español (Latinoamérica)";
			case "uk":
				return "Українська";
			case "ja":
				return "日本語";
			case "de":
				return "Deutsch";
			case "pt":
				return "Português";
			case "ru":
				return "Русский";
			case "fr":
				return "Français";
			case "it":
				return "Italiano";
			case "tr":
				return "Türkçe";
			case "es":
				return "Español";
			case "cs":
				return "Čeština";
			case "ko":
				return "한국어";
			case "pl":
				return "Polski";
			case "en":
				return "English";
			case "th":
				return "ไทย";
			case "zh-Hant":
				return "中文 (繁體)";
			case "zh-Hans":
				return "中文 (简体)";
			default:
				return string.Empty;
			}
		}
	}
}

using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.UI.Localization
{
	public class LocalizationUtility
	{
		public static bool IsEnglish()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2211E9F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetLocalizedString(string table, string key, string defaultEnglishString, bool useEnglishDefaultIfAvailable = true)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2211EFB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetLocalizedString(string table, string key)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212091) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetLocalizedString(string table, string key, Dictionary<string, string> smartStrings)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22121D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetLocalizedDamageSource(string source)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22123BC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static bool HasLocalizedString(string table, string key)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212505) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static LocalizedString GetLocalizedStringReference(string table, string key)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2212644) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static string GetStatName(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212772) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetStatDesc(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2210742) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetCharacterName(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22128AD) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'character' (function parameter, type ECharacter)}) and cannot be created as IL.");
		}

		public static string GetEnemyName(EEnemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212932) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetRarity(ERarity rarity)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22129A2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetRarity(EItemRarity rarity)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212A12) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetAchievementType(EAchievementType achievementType)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212A82) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string GetLanguageName(Locale locale)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2212AC4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetLanguageName(string code)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2212C95) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}

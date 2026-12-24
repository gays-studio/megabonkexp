using System.Collections.Generic;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Utility
{
	public static class MyColorUtility
	{
		public const string white = "#ffffff";

		public static string positiveColorString;

		public static string negativeColorString;

		public static Color aegisColor;

		public static Color weakAegisColor;

		public static Color bleedColor;

		public static Color tier1Color;

		public static Color tier2Color;

		public static Color tier3Color;

		private static Dictionary<EStatCategory, Color> statCategoryColors;

		private static Color hasteColor;

		private static Color magnetColor;

		private static Color shieldColor;

		private static Color timeFreezeColor;

		private static Color healthColor;

		private static Color rageColor;

		private static Color stonksColor;

		private static Color newColor;

		private static Color commonColor;

		private static Color uncommonColor;

		private static Color rareColor;

		private static Color epicColor;

		private static Color legendaryColor;

		public static Color interactOutlineColor;

		public static Color interactDisabledOutlineColor;

		public static string requirementCompletedColor;

		public static string requirementMissingColor;

		public static Color evadeColor;

		public static Color evadePhantomColor;

		public static Color critMegaColor;

		public static Color bonkColor;

		public static Color poisonColor;

		public static Color fireColor;

		public static Color executeColor;

		public static Color echoColor;

		public static Color bloodmarkColor;

		private static Color warningRed;

		private static Color warningBlue;

		private static Color warningMagenta;

		private static Color warningWhite;

		private static Color warningYellow;

		private static Color easyColor;

		private static Color mediumColor;

		private static Color hardColor;

		private static Color cookedColor;

		private static Color rankTier1Color;

		private static Color rankTier2Color;

		private static Color rankTier3Color;

		private static Color rankTier4Color;

		private static Color rankTier5Color;

		private static Color rankTier6Color;

		public static void Init()
		{
		}

		public static Color GetStatCategoryColor(EStatCategory statCategory)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220BA9F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static Color StringToColor(string s)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220BB30) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static Color PickupToColor(EPickup ePickup)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x220BB6F) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public static Color RarityToColor(ERarity rarity)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x220BDA2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetRarityColorBackground(ERarity rarity)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220BF49) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static Color GetRarityColorBackground(EItemRarity rarity)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220BFA0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetItemRarityColor(EItemRarity rarity)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x220C192) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetDamageEffectColor(EDamageEffect effect)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x220C2DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetStatTextColor(bool isPositive)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220C52D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetRedToGreenGradient(float t)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x220C571) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}

		public static Color GetHealthBarColor(EHpBarColor color)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x220C598) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public static Color GetWarningColor(EHpBarColor color)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x220C612) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetTierColor(int tier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220C772) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetRankColor(int rank)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x220C837) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color DifficultyToColor(EAchievementDifficulty difficulty)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x220CA12) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static Color GetHexToColor(string hex)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220CB60) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static string ColorToHex(Color color)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x220CB82) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		static MyColorUtility()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x220CEAD) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}

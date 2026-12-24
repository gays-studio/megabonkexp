using System.Collections.Generic;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public static class StatUtility
	{
		public static string GetUpgradeDescriptionWeapon(List<StatModifier> modifiers, WeaponData weaponData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227B4F0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetUpgradeDescriptionTome(List<StatModifier> modifiers, TomeData tomeData)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227B830) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetUpgradeDescriptionWeaponModifier(StatModifier modifier, WeaponData weaponData, string color = "#ffffff")
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227B5F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetUpgradeDescriptionTomeModifier(StatModifier modifier, TomeData tomeData, string color = "#ffffff")
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227B945) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetUpgradeDescriptionStat(StatModifier modifier, string color = "#ffffff")
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227C10E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string EncapsulateNumber(string number, string color)
		{
			throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x227C26A) is corrupt (Missing created local or type of array) and cannot be created as IL.");
		}

		public static string EncapsulateNumber(float number, string color)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227C37D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
		}

		public static string GetModificationString(StatModifier modifier, bool addOneToMultiplication = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227C1E4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true, bool usePrefix = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227BDD4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static string GetWeaponModificationString(EStatModifyType modifyType, EStat stat, float value, bool addOneToMultiplication = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227BC1D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static string ModifyStatName(string statName, EWeapon eWeapon)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x227BBC3) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public static float GetRarityValue(float value, ERarity rarity, int decimals = 2)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x227C3C0) is corrupt (Found null operand in Arguments: []) and cannot be created as IL.");
		}

		public static EStatCategory GetStatCategory(EStat eStat)
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x227C4B2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

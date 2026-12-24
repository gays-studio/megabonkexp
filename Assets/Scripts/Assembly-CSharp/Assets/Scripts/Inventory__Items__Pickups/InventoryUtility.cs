using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts._Data;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class InventoryUtility
	{
		public const int MAX_WEAPON_LEVEL_BASE = 40;

		public const int MAX_TOME_LEVEL_BASE = 99;

		public static List<IUpgradable> GetRandomUpgrades()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2259848) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<ItemData> GetRandomItemsMoai(int moaiLuckMode)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225A10F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static List<ItemData> GetRandomItemsShadyGuy(EItemRarity itemRarity)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225AE2F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static int GetNumUpgrades()
		{
			return 3;
		}

		private static bool CanUnlockItem(IUpgradable upgradable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2259ED1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static bool CanUnlockWeapons()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225B4FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool CanUnlockTomes()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225B40F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetNumAvailableWeaponSlots()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B669) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static int GetNumAvailableTomeSlots()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B759) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static int GetNumMaxWeaponSlots()
		{
			return 4;
		}

		public static int GetNumMaxTomeSlots()
		{
			return 4;
		}

		public static int GetWeaponMaxLevel()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B7D1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int GetTomeMaxLevel()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225B8D1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int GetNumExtraWeaponLevels()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225B837) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetNumExtraTomeLevels()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225B937) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

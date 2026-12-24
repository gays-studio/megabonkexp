using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public static class RunUnlockables
	{
		public static HashSet<ItemData> banishedItems;

		public static HashSet<UnlockableBase> banishedUpgradables;

		public static Dictionary<EItemRarity, List<ItemData>> availableItems;

		private static Dictionary<EItem, int> numItemsPickedupThisRun;

		public static Action A_Inited;

		private static int maxOverpoweredLamps;

		private static int maxAnvils;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225FD70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22600F0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnNewRunStarted()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22604F4) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Testing()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2260DBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void AddItemToPool(ItemData item)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2260BBA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnItemAdded(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2260F19) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private static void OnItemRemoved(EItem eItem, bool whatever)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2261485) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'eItem' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.Items.EItem)}) and cannot be created as IL.");
		}

		private static void OnAchievementUnlocked(MyAchievement ach)
		{
		}

		public static void BanishItem(ItemData unlockable)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2261672) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void BanishUpgradable(UnlockableBase upgradable)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22617E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static RunUnlockables()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22618BA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

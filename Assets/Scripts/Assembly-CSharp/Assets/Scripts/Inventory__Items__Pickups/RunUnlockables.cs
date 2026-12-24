using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;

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
			GameManager.A_RunStarted += OnNewRunStarted;
			MyAchievements.A_Unlocked += OnAchievementUnlocked;
			ItemInventory.A_ItemAdded += OnItemAdded;
			ItemInventory.A_ItemRemoved += OnItemRemoved;
		}

		public static void Cleanup()
		{
			GameManager.A_RunStarted -= OnNewRunStarted;
			MyAchievements.A_Unlocked -= OnAchievementUnlocked;
			ItemInventory.A_ItemAdded -= OnItemAdded;
			ItemInventory.A_ItemRemoved -= OnItemRemoved;
		}

		private static void OnNewRunStarted()
		{
			banishedItems = new HashSet<ItemData>();
			banishedUpgradables = new HashSet<UnlockableBase>();
			numItemsPickedupThisRun = new Dictionary<EItem, int>();
			availableItems = new Dictionary<EItemRarity, List<ItemData>>();
			foreach (EItemRarity value in Enum.GetValues(typeof(EItemRarity)))
			{
				availableItems.Add(value, new List<ItemData>());
			}
			foreach (ItemData unsortedItem in DataManager.Instance.unsortedItems)
			{
				if (MyAchievements.IsAvailable(unsortedItem) && unsortedItem.inItemPool)
				{
					AddItemToPool(unsortedItem);
				}
			}
			A_Inited?.Invoke();
		}

		public static void Testing()
		{
			OnNewRunStarted();
		}

		private static void AddItemToPool(ItemData item)
		{
			if (!availableItems.ContainsKey(item.rarity))
			{
				availableItems.Add(item.rarity, new List<ItemData>());
			}
			availableItems[item.rarity].Add(item);
		}

		private static void OnItemAdded(EItem eItem)
		{
			if (!numItemsPickedupThisRun.ContainsKey(eItem))
			{
				numItemsPickedupThisRun[eItem] = 0;
			}
			numItemsPickedupThisRun[eItem]++;
			int maxAmount = DataManager.Instance.GetItem(eItem).maxAmount;
			int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(eItem);
			if (maxAmount > 0 && amount >= maxAmount)
			{
				ItemData item = DataManager.Instance.GetItem(eItem);
				if (availableItems[item.rarity].Contains(item))
				{
					availableItems[item.rarity].Remove(item);
				}
			}
			int maxAmountPerRun = DataManager.Instance.GetItem(eItem).maxAmountPerRun;
			if (maxAmountPerRun > 0 && numItemsPickedupThisRun[eItem] >= maxAmountPerRun)
			{
				ItemData item2 = DataManager.Instance.GetItem(eItem);
				if (availableItems[item2.rarity].Contains(item2))
				{
					availableItems[item2.rarity].Remove(item2);
				}
				MyLogger.LogError("Removed from pool: " + item2.eItem + ", amount: " + numItemsPickedupThisRun[eItem] + "/" + maxAmountPerRun);
			}
		}

		private static void OnItemRemoved(EItem eItem, bool whatever)
		{
			int maxAmount = DataManager.Instance.GetItem(eItem).maxAmount;
			int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(eItem);
			if (maxAmount > 0 && amount == maxAmount - 1)
			{
				ItemData item = DataManager.Instance.GetItem(eItem);
				if (!availableItems[item.rarity].Contains(item))
				{
					availableItems[item.rarity].Add(item);
				}
			}
		}

		private static void OnAchievementUnlocked(MyAchievement ach)
		{
		}

		public static void BanishItem(ItemData unlockable)
		{
			banishedItems.Add(unlockable);
			if (availableItems[unlockable.rarity].Contains(unlockable))
			{
				availableItems[unlockable.rarity].Remove(unlockable);
			}
		}

		public static void BanishUpgradable(UnlockableBase upgradable)
		{
			banishedUpgradables.Add(upgradable);
		}

		static RunUnlockables()
		{
			availableItems = new Dictionary<EItemRarity, List<ItemData>>();
			numItemsPickedupThisRun = new Dictionary<EItem, int>();
			maxOverpoweredLamps = 2;
			maxAnvils = 1;
		}
	}
}

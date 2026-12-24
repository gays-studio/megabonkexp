using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Progression;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class InventoryUtility
	{
		public const int MAX_WEAPON_LEVEL_BASE = 40;

		public const int MAX_TOME_LEVEL_BASE = 99;

		public static List<IUpgradable> GetRandomUpgrades()
		{
			List<IUpgradable> list = new List<IUpgradable>();
			List<IUpgradable> list2 = new List<IUpgradable>();
			list2.AddRange(UnlockUtility.GetAvailableWeapons());
			list2.AddRange(UnlockUtility.GetAvailableTomes());
			List<IUpgradable> list3 = new List<IUpgradable>();
			List<IUpgradable> list4 = new List<IUpgradable>();
			foreach (IUpgradable item3 in list2)
			{
				int level = item3.GetLevel();
				if (level < item3.GetMaxLevel())
				{
					if (level <= 0)
					{
						if (CanUnlockItem(item3))
						{
							list4.Add(item3);
						}
					}
					else
					{
						list3.Add(item3);
					}
				}
			}
			int num = Mathf.Min(GetNumUpgrades(), list4.Count + list3.Count);
			double num2 = 1f / (float)num;
			for (int i = 0; i < num; i++)
			{
				if (list4.Count > 0 && (list3.Count <= 0 || !(MyRandom.random.NextDouble() < num2)))
				{
					IUpgradable item = list4[MyRandom.random.Next(0, list4.Count)];
					list4.Remove(item);
					list.Add(item);
				}
				else
				{
					IUpgradable item2 = list3[MyRandom.random.Next(0, list3.Count)];
					list3.Remove(item2);
					list.Add(item2);
				}
			}
			return list;
		}

		public static List<ItemData> GetRandomItemsMoai(int moaiLuckMode)
		{
			List<ItemData> list = new List<ItemData>();
			Dictionary<EItemRarity, List<ItemData>> dictionary = new Dictionary<EItemRarity, List<ItemData>>();
			foreach (KeyValuePair<EItemRarity, List<ItemData>> availableItem in RunUnlockables.availableItems)
			{
				dictionary.Add(availableItem.Key, new List<ItemData>());
				foreach (ItemData item in availableItem.Value)
				{
					dictionary[availableItem.Key].Add(item);
				}
			}
			int num = ((moaiLuckMode == 0) ? 2 : 3);
			for (int i = 0; i < num; i++)
			{
				float stat = PlayerStats.GetStat(EStat.Luck);
				float luck = moaiLuckMode switch
				{
					2 => stat * 1.5f,
					0 => stat * 0.5f,
					_ => stat,
				};
				EItemRarity eItemRarity = Rarity.GetItemRarity(luck);
				if (moaiLuckMode == 3)
				{
					eItemRarity = EItemRarity.Legendary;
				}
				if (dictionary[eItemRarity].Count > 0)
				{
					ItemData item2 = dictionary[eItemRarity][MyRandom.random.Next(0, dictionary[eItemRarity].Count)];
					dictionary[eItemRarity].Remove(item2);
					list.Add(item2);
				}
			}
			return list;
		}

		public static List<ItemData> GetRandomItemsShadyGuy(EItemRarity itemRarity)
		{
			List<ItemData> list = new List<ItemData>();
			Dictionary<EItemRarity, List<ItemData>> dictionary = new Dictionary<EItemRarity, List<ItemData>>();
			foreach (KeyValuePair<EItemRarity, List<ItemData>> availableItem in RunUnlockables.availableItems)
			{
				dictionary.Add(availableItem.Key, new List<ItemData>());
				foreach (ItemData item in availableItem.Value)
				{
					if (item.eItem != EItem.GoldenRing || !(Random.Range(0f, 1f) > 0.0025f))
					{
						dictionary[availableItem.Key].Add(item);
					}
				}
			}
			for (int i = 0; i < 3; i++)
			{
				EItemRarity eItemRarity = Rarity.GetItemRarity(PlayerStats.GetStat(EStat.Luck) * 0.5f);
				if (eItemRarity < itemRarity)
				{
					eItemRarity = itemRarity;
				}
				if (dictionary[eItemRarity].Count > 0)
				{
					ItemData item2 = dictionary[eItemRarity][MyRandom.random.Next(0, dictionary[eItemRarity].Count)];
					dictionary[eItemRarity].Remove(item2);
					list.Add(item2);
				}
			}
			return list;
		}

		private static int GetNumUpgrades()
		{
			return 3;
		}

		private static bool CanUnlockItem(IUpgradable upgradable)
		{
			if (upgradable.GetType() == typeof(TomeData))
			{
				return CanUnlockTomes();
			}
			if (upgradable.GetType() == typeof(WeaponData))
			{
				return CanUnlockWeapons();
			}
			return true;
		}

		private static bool CanUnlockWeapons()
		{
			return MyPlayer.Instance.inventory.weaponInventory.GetNumWeapons() < GetNumAvailableWeaponSlots();
		}

		private static bool CanUnlockTomes()
		{
			return MyPlayer.Instance.inventory.tomeInventory.GetNumTomes() < GetNumAvailableTomeSlots();
		}

		public static int GetNumAvailableWeaponSlots()
		{
			if (ChallengesTracker.HasChallengeModifier("minimalist"))
			{
				return 1;
			}
			return DataManager.Instance.GetShopItemData(EShopItem.Weapons).GetLevel() + 2;
		}

		public static int GetNumAvailableTomeSlots()
		{
			if (ChallengesTracker.HasChallengeModifier("minimalist"))
			{
				return 1;
			}
			return DataManager.Instance.GetShopItemData(EShopItem.Tomes).GetLevel() + 2;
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
			return 40 + GetNumExtraWeaponLevels();
		}

		public static int GetTomeMaxLevel()
		{
			return 99 + GetNumExtraTomeLevels();
		}

		public static int GetNumExtraWeaponLevels()
		{
			if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
			{
				return 0;
			}
			ItemBase item = MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Pot);
			if (item != null)
			{
				return ((ItemPotSteel)item).weaponLevels;
			}
			return 0;
		}

		public static int GetNumExtraTomeLevels()
		{
			if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
			{
				return 0;
			}
			ItemBase item = MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.WizardsHat);
			if (item != null)
			{
				return ((ItemWizardsHat)item).tomeLevels;
			}
			return 0;
		}
	}
}

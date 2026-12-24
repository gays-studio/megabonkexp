using System;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items
{
	public static class ItemUtility
	{
		public static ItemData GetRandomChestItem(EChest chestType, float luck)
		{
			if (SaveManager.Instance?.stats?.stats?.ContainsKey(EMyStat.chestsOpened.ToString()) == true)
			{
				int num = (int)SaveManager.Instance.stats.stats[EMyStat.chestsOpened.ToString()].value;
				if (num <= 6)
				{
					EItemRarity rarity = EItemRarity.Common;
					if (num == 1)
					{
						rarity = EItemRarity.Rare;
					}
					else if (num == 3)
					{
						rarity = EItemRarity.Epic;
					}
					else if (num == 6)
					{
						rarity = EItemRarity.Legendary;
					}
					return GetRandomItemFromRarity(rarity);
				}
			}
			EItemRarity rarity2;
			switch (chestType)
			{
			case EChest.Normal:
			case EChest.Free:
			case EChest.FreeCrypt:
			case EChest.Ghost:
				rarity2 = Rarity.GetItemRarity(luck);
				break;
			case EChest.Corrupt:
				rarity2 = EItemRarity.Corrupted;
				break;
			default:
				throw new Exception("Chest not implemented: " + chestType);
			}
			return GetRandomItemFromRarity(rarity2);
		}

		public static ItemData GetRandomItem(float luck)
		{
			return GetRandomItemFromRarity(Rarity.GetItemRarity(luck));
		}

		public static ItemData GetRandomItemFromRarity(EItemRarity rarity)
		{
			if (rarity == EItemRarity.Legendary && UnityEngine.Random.Range(0f, 1f) < 0.0025f && MyStats.GetStat(EMyStat.runs.ToString()) >= 6f)
			{
				return DataManager.Instance.GetItem(EItem.GoldenRing);
			}
			return RunUnlockables.availableItems[rarity][MyRandom.random.Next(0, RunUnlockables.availableItems[rarity].Count)];
		}

		public static bool TryProc(float procCoefficient, float baseProcChance)
		{
			return (double)(procCoefficient * baseProcChance) > MyRandom.random.NextDouble();
		}
	}
}

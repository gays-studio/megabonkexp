using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public static class Rarity
	{
		public static ERarity GetUpgradeOfferRarity(float luck)
		{
			ERarity[] array = new ERarity[5]
			{
				ERarity.Common,
				ERarity.Uncommon,
				ERarity.Rare,
				ERarity.Epic,
				ERarity.Legendary
			};
			float[] array2 = new float[5] { 1.5f, 0.3f, 0.15f, 0.04f, 0.0085f };
			CalculateRarityWeights(array2, luck);
			float num = UnityEngine.Random.Range(0f, 1f);
			float num2 = 0f;
			for (int i = 0; i < array2.Length; i++)
			{
				num2 += array2[i];
				if (num <= num2)
				{
					return array[i];
				}
			}
			return ERarity.Common;
		}

		public static ERarity GetEncounterOfferRarity(float luck)
		{
			return GetUpgradeOfferRarity(luck);
		}

		public static EItemRarity GetItemRarity(float luck)
		{
			List<EItemRarity> list = new List<EItemRarity>();
			List<float> list2 = new List<float>();
			if (RunUnlockables.availableItems[EItemRarity.Common].Count > 0)
			{
				list.Add(EItemRarity.Common);
				list2.Add(70f);
			}
			if (RunUnlockables.availableItems[EItemRarity.Rare].Count > 0)
			{
				list.Add(EItemRarity.Rare);
				list2.Add(15f);
			}
			if (RunUnlockables.availableItems[EItemRarity.Epic].Count > 0)
			{
				list.Add(EItemRarity.Epic);
				list2.Add(6f);
			}
			if (RunUnlockables.availableItems[EItemRarity.Legendary].Count > 0)
			{
				list.Add(EItemRarity.Legendary);
				list2.Add(1.5f);
			}
			if (list2.Count == 0)
			{
				return EItemRarity.Common;
			}
			float[] array = list2.ToArray();
			CalculateRarityWeights(array, luck);
			float num = UnityEngine.Random.Range(0f, 1f);
			float num2 = 0f;
			for (int i = 0; i < array.Length; i++)
			{
				num2 += array[i];
				if (num <= num2)
				{
					return list[i];
				}
			}
			return EItemRarity.Common;
		}

		public static EItemRarity GetShadyGuyRarity(float luck, float[] customWeights = null)
		{
			EItemRarity[] array = new EItemRarity[4]
			{
				EItemRarity.Common,
				EItemRarity.Rare,
				EItemRarity.Epic,
				EItemRarity.Legendary
			};
			float[] array2 = new float[4] { 1f, 0.5f, 0.25f, 0.125f };
			if (customWeights != null)
			{
				array2 = customWeights;
			}
			CalculateRarityWeights(array2, luck);
			float num = UnityEngine.Random.Range(0f, 1f);
			float num2 = 0f;
			for (int i = 0; i < array2.Length; i++)
			{
				num2 += array2[i];
				if (num <= num2)
				{
					return array[i];
				}
			}
			return EItemRarity.Common;
		}

		public static void CalculateRarityWeights(float[] rarityWeights, float luck)
		{
			float num = Mathf.Log(luck + 1f);
			for (int i = 0; i < rarityWeights.Length; i++)
			{
				float num2 = rarityWeights.Length - 1 - i;
				rarityWeights[i] *= Mathf.Pow(1.5f, (0f - num2) * 1.5f * num);
			}
			float num3 = rarityWeights.Sum();
			for (int j = 0; j < rarityWeights.Length; j++)
			{
				rarityWeights[j] /= num3;
			}
		}

		public static float GetMultiplier(ERarity rarity)
		{
			switch (rarity)
			{
			case ERarity.Uncommon:
				return 1.2f;
			case ERarity.Rare:
				return 1.4f;
			case ERarity.Epic:
				return 1.6f;
			case ERarity.Legendary:
				return 2f;
			default:
				return 1f;
			}
		}
	}
}

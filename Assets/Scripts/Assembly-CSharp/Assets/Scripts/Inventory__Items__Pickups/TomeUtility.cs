using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Tomes;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class TomeUtility
	{
		private static float balanceTomeValue = 0.015f;

		private static float chaosTomeMultiplier = 1.4f;

		public static void CheckSpecialTomes(TomeData tomeData, ERarity rarity)
		{
			switch (tomeData.eTome)
			{
			case ETome.Chaos:
			{
				StatModifier statModifier2 = EncounterUtility.GetRandomStatOffers(1, false, false)[0].effects[0].statModifier;
				statModifier2.modification *= chaosTomeMultiplier;
				statModifier2.modification = StatUtility.GetRarityValue(statModifier2.modification, rarity, 3);
				MyPlayer.Instance.inventory.statInventory.ChangeStat(statModifier2, true, 0f, false);
				UiManager.Instance.scoreUi.AddScore(statModifier2, true);
				break;
			}
			case ETome.Gambler:
			{
				StatModifier statModifier = EncounterUtility.GetRandomStatOffers(1)[0].effects[0].statModifier;
				statModifier.modification *= 1.5f;
				statModifier.modification = StatUtility.GetRarityValue(statModifier.modification, rarity, 3);
				bool flag = MyRandom.random.NextDouble() > 0.25;
				if (!flag)
				{
					statModifier.modification = 0f - statModifier.modification;
				}
				MyPlayer.Instance.inventory.statInventory.ChangeStat(statModifier, true, 0f, false);
				UiManager.Instance.scoreUi.AddScore(statModifier, flag);
				break;
			}
			case ETome.Hoarder:
			{
				Vector3 randomSpawnPositionOnMap = SpawnPositions.GetRandomSpawnPositionOnMap();
				if (randomSpawnPositionOnMap == SpawnPositions.INVALID_POS)
				{
					MyLogger.LogError("FAILED TO FIND RANDOM POSITION ON MAP...");
				}
				else
				{
					EffectManager.Instance.SpawnChest(EffectManager.Instance.openChestNormal, randomSpawnPositionOnMap);
				}
				break;
			}
			}
		}

		public static string GetUpgradeDescription(TomeData tomeData, ERarity rarity)
		{
			if (tomeData.eTome == ETome.Balance)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				float num = StatUtility.GetRarityValue(balanceTomeValue, rarity, 3) * 100f;
				dictionary.Add("value", string.Format("+{0}%", num));
				return LocalizationUtility.GetLocalizedString("Tomes", "TOME_BALANCE_DESC", dictionary);
			}
			return "No description for: " + tomeData.eTome;
		}
	}
}

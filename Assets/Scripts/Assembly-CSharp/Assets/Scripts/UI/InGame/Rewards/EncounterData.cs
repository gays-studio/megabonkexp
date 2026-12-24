using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.UI.InGame.Rewards
{
	[CreateAssetMenu(menuName = "Me/EncounterData")]
	public class EncounterData : ScriptableObject
	{
		public EEncounter encounterType;

		public EncounterOffer[] offers;

		public LocalizedString localizedName;

		public LocalizedString localizedDescription;

		public string GetName()
		{
			return localizedName.GetLocalizedString();
		}

		public string GetDescription()
		{
			return localizedDescription.GetLocalizedString();
		}

		public EncounterOffer[] GetOffers()
		{
			if (encounterType == EEncounter.BalanceShrine)
			{
				return EncounterUtility.GetBalanceShrineOffers(2).ToArray();
			}
			if (encounterType == EEncounter.RandomStats)
			{
				EncounterOffer[] array = EncounterUtility.GetRandomStatOffers(3, ChargeShrine.lastRewardShrine.isGolden, useShrineStats: true).ToArray();
				if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Wrench) is ItemWrench itemWrench)
				{
					EncounterOffer[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						EffectStat[] effects = array2[i].effects;
						for (int j = 0; j < effects.Length; j++)
						{
							effects[j].statModifier.modification *= itemWrench.GetChargeRewardMultiplier();
						}
					}
				}
				return array;
			}
			return offers;
		}

		public bool HasRarity()
		{
			return encounterType == EEncounter.RandomStats;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
	[CreateAssetMenu(menuName = "Me/UpgradeData", order = 1)]
	public class UpgradeData : ScriptableObject
	{
		public List<StatModifier> upgradeModifiers;

		public List<StatModifier> GetUpgradeOffer(ERarity rarity, EWeapon eWeapon)
		{
			List<StatModifier> list = new List<StatModifier>();
			float multiplier = Rarity.GetMultiplier(rarity);
			List<StatModifier> list2 = new List<StatModifier>(upgradeModifiers);
			if (MyPlayer.Instance.inventory.weaponInventory.weapons.ContainsKey(eWeapon))
			{
				_ = MyPlayer.Instance.inventory.weaponInventory.weapons[eWeapon];
			}
			int num = 1;
			if (rarity != ERarity.Common || UnityEngine.Random.Range(0, 2) == 1)
			{
				num = ((list2.Count >= 2) ? 2 : 1);
			}
			for (int i = 0; i < MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.Anvil); i++)
			{
				if (num >= list2.Count)
				{
					break;
				}
				num++;
			}
			for (int j = 0; j < num; j++)
			{
				int index = MyRandom.random.Next(0, list2.Count);
				list.Add(GetRandomModifier(list2[index], multiplier));
				list2.RemoveAt(index);
			}
			return list;
		}

		private StatModifier GetRandomModifier(StatModifier randomModifier, float multiplier)
		{
			return new StatModifier
			{
				stat = randomModifier.stat,
				modification = (float)Math.Round(randomModifier.modification * multiplier, 2),
				modifyType = randomModifier.modifyType
			};
		}
	}
}

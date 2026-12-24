using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Upgrades
{
	[CreateAssetMenu(menuName = "Me/UpgradeData", order = 1)]
	public class UpgradeData : ScriptableObject
	{
		public List<StatModifier> upgradeModifiers;

		public List<StatModifier> GetUpgradeOffer(ERarity rarity, EWeapon eWeapon)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2273DC5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private StatModifier GetRandomModifier(StatModifier randomModifier, float multiplier)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2274214) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

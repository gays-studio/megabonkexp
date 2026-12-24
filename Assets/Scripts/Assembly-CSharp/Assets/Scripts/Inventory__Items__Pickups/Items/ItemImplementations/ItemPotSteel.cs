using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemPotSteel : ItemBase
	{
		private int weaponLevelsPerAmountMax;

		private int weaponLevelsPerAmountMin;

		private int startFalloffAtAmount;

		public int weaponLevels;

		protected override void OnInitOrAmountChanged()
		{
			weaponLevels += GetLevelsForAmount(weaponLevelsPerAmountMin, weaponLevelsPerAmountMax);
		}

		private int GetLevelsForAmount(int minPerAmount, int maxPerAmount)
		{
			int num = maxPerAmount;
			if (amount - startFalloffAtAmount > 0)
			{
				num = maxPerAmount - (amount - startFalloffAtAmount);
				if (num < minPerAmount)
				{
					return minPerAmount;
				}
			}
			return num;
		}

		public ItemPotSteel(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			weaponLevelsPerAmountMax = 10;
			weaponLevelsPerAmountMin = 2;
			startFalloffAtAmount = 1;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
		}

		public override bool HasPreAttackProc()
		{
			return false;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{weaponLevelsPerAmountMax}");
			dictionary.Add("value2", $"{weaponLevelsPerAmountMin}");
			dictionary.Add("value3", $"{startFalloffAtAmount + weaponLevelsPerAmountMax - weaponLevelsPerAmountMin}");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

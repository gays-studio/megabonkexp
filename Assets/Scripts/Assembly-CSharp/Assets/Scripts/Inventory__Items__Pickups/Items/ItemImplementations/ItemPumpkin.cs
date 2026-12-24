using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemPumpkin : ItemBase
	{
		private int extraPotsPerAmount;

		private float rewardMultiplierPerAmount;

		public float GetRewardMultiplier()
		{
			return (float)amount * rewardMultiplierPerAmount + 1f;
		}

		public int GetExtraPotsSmall()
		{
			return extraPotsPerAmount * amount;
		}

		public int GetExtraPotsBig()
		{
			return Mathf.RoundToInt((float)GetExtraPotsSmall() * 0.25f);
		}

		public ItemPumpkin(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			extraPotsPerAmount = 8;
			rewardMultiplierPerAmount = 0.18f;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		protected override void OnInitOrAmountChanged()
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
			dictionary.Add("value", $"+{extraPotsPerAmount}");
			dictionary.Add("value2", $"{rewardMultiplierPerAmount * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

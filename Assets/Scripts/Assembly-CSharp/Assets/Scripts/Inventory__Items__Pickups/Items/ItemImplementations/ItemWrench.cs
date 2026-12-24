using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.Localization;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemWrench : ItemBase
	{
		private float chargeSpeedIncrease;

		private float chargeRewardIncrease;

		public float GetChargeSpeedIncrease()
		{
			return (float)amount * chargeSpeedIncrease;
		}

		public float GetChargeRewardMultiplier()
		{
			return (float)amount * chargeRewardIncrease + 1f;
		}

		protected override void OnInitOrAmountChanged()
		{
		}

		public ItemWrench(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			chargeSpeedIncrease = 0.04f;
			chargeRewardIncrease = 0.075f;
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
			dictionary.Add("charge_shrine", LocalizationUtility.GetLocalizedString("Game_Interactables", "CHARGE_SHRINE_NAME"));
			dictionary.Add("value1", $"{chargeSpeedIncrease * 100f}");
			dictionary.Add("value2", $"{chargeRewardIncrease * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

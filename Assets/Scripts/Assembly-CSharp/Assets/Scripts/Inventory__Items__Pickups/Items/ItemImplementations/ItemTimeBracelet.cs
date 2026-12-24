using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemTimeBracelet : ItemBase
	{
		private float damagePerAmount;

		protected override void OnInitOrAmountChanged()
		{
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.XpIncreaseMultiplier,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * damagePerAmount
			};
			SetStat(statModifier);
		}

		public ItemTimeBracelet(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			damagePerAmount = 0.08f;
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
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.XpIncreaseMultiplier) ?? "");
			dictionary.Add("value1", $"+{damagePerAmount * 100f}%");
			dictionary.Add("time_bracelet", LocalizationUtility.GetLocalizedString("ItemsGray", "TimeBracelet_NAME"));
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

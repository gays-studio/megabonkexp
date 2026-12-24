using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemMedkit : ItemBase
	{
		private float hpRegenPerAmount = 45f;

		protected override void OnInitOrAmountChanged()
		{
			SetStat(new StatModifier
			{
				stat = EStat.HealthRegen,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * hpRegenPerAmount
			});
		}

		public ItemMedkit(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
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
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.HealthRegen) ?? "");
			dictionary.Add("value1", $"+{hpRegenPerAmount}");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

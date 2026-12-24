using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemTurboSocks : ItemBase
	{
		private float moveSpeedPerAmount;

		protected override void OnInitOrAmountChanged()
		{
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.MoveSpeedMultiplier,
				modifyType = EStatModifyType.Addition,
				modification = (float)amount * moveSpeedPerAmount
			};
			SetStat(statModifier);
		}

		public ItemTurboSocks(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			moveSpeedPerAmount = 0.15f;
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
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.MoveSpeedMultiplier) ?? "");
			dictionary.Add("value1", $"+{moveSpeedPerAmount * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

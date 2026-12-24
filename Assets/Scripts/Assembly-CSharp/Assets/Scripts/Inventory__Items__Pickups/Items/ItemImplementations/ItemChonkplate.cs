using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemChonkplate : ItemBase
	{
		private float overhealPerAmount = 0.75f;

		private float lifestealPerAmount = 0.2f;

		protected override void OnInitOrAmountChanged()
		{
			SetStat(new StatModifier
			{
				stat = EStat.Overheal,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * overhealPerAmount
			});
			SetStat(new StatModifier
			{
				stat = EStat.Lifesteal,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * lifestealPerAmount
			});
		}

		public ItemChonkplate(ItemInventory itemInventoryRef)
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

		protected override Dictionary<string, object> GetLocalizationKeys()
		{
			return new Dictionary<string, object>
			{
				{
					"stat1",
					EnumUtility.EnumToReadable(EStat.MaxHealth) ?? ""
				},
				{
					"stat2",
					EnumUtility.EnumToReadable(EStat.Overheal) ?? ""
				},
				{
					"stat3",
					EnumUtility.EnumToReadable(EStat.Lifesteal) ?? ""
				},
				{
					"value1",
					$"{overhealPerAmount * 100f}%"
				},
				{
					"value2",
					$"{100f * lifestealPerAmount}%"
				}
			};
		}
	}
}

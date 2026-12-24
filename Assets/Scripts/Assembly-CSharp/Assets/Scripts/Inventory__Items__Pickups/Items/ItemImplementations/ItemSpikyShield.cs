using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemSpikyShield : ItemBase
	{
		private float armorPerAmount;

		private float retaliationPerArmorPerAmount;

		private float lastStoredArmor;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.Armor,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * armorPerAmount
			};
			SetStat(statModifier);
			nextUpdateTime = MyTime.time + 1f;
		}

		private void UpdateRetaliation()
		{
			float statRaw = PlayerStats.GetStatRaw(EStat.Armor);
			if (lastStoredArmor != statRaw)
			{
				StatModifier statModifier = new StatModifier
				{
					stat = EStat.Thorns,
					modifyType = EStatModifyType.Flat,
					modification = retaliationPerArmorPerAmount * (float)amount * statRaw
				};
				SetStat(statModifier);
				lastStoredArmor = statRaw;
			}
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextUpdateTime))
			{
				nextUpdateTime = MyTime.time + 1f;
				UpdateRetaliation();
			}
		}

		public ItemSpikyShield(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			armorPerAmount = 0.1f;
			retaliationPerArmorPerAmount = 200f;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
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
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.Thorns) ?? "");
			dictionary.Add("stat2", EnumUtility.EnumToReadable(EStat.Armor) ?? "");
			dictionary.Add("value1", $"+{retaliationPerArmorPerAmount / 100f}");
			dictionary.Add("value2", "1%");
			dictionary.Add("value3", $"{armorPerAmount * 100f}%");
			return dictionary;
		}
	}
}

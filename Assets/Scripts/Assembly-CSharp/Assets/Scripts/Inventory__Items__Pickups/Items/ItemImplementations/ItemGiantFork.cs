using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGiantFork : ItemBase
	{
		private float critChancePerAmount = 0.15f;

		private float megaCritChancePerAmount = 0.14f;

		private float megaCritChance;

		private float megaCritDamageMultiplier = 4f;

		private float extraDamageMultiplierPerAmount = 0.15f;

		private float finalMegacritMultiplier = 4f;

		protected override void OnInitOrAmountChanged()
		{
			megaCritChance = (float)amount * megaCritChancePerAmount;
			SetStat(new StatModifier
			{
				stat = EStat.CritChance,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * critChancePerAmount
			});
			finalMegacritMultiplier = megaCritDamageMultiplier;
			if (amount > 1)
			{
				finalMegacritMultiplier += (float)(amount - 1) * extraDamageMultiplierPerAmount;
			}
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
			if (dc.crit && !(dc.enemy == null) && ItemUtility.TryProc(megaCritChance, dc.procCoefficient))
			{
				dc.damageEffect = EDamageEffect.Megacrit;
				itemAttackModifier.AddMultiplier(finalMegacritMultiplier);
			}
		}

		public override bool HasPreAttackProc()
		{
			return true;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
		}

		public override bool HasOnHitEffectProc()
		{
			return false;
		}

		public ItemGiantFork(ItemInventory itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"{megaCritChancePerAmount * 100f}");
			dictionary.Add("stat2", EnumUtility.EnumToReadable(EStat.CritChance) ?? "");
			dictionary.Add("value2", $"+{critChancePerAmount * 100f}%");
			dictionary.Add("value3", $"{extraDamageMultiplierPerAmount * 100f}");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

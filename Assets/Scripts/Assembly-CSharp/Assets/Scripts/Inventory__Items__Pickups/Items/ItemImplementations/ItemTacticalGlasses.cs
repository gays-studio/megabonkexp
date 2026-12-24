using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemTacticalGlasses : ItemBase
	{
		private float damagePerAmount;

		private float additiveDamage;

		protected override void OnInitOrAmountChanged()
		{
			additiveDamage = (float)amount * damagePerAmount;
		}

		public ItemTacticalGlasses(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			damagePerAmount = 0.2f;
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
			if ((UnityEngine.Object)dc.enemy != (UnityEngine.Object)null && !(dc.enemy.GetHpRatio() < 0.9f))
			{
				itemAttackModifier.AddAdditive(additiveDamage);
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"+{damagePerAmount * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

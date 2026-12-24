using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.Localization;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemUnstableTransfusion : ItemBase
	{
		private float chanceToStackPerAmount;

		private float totalChance;

		protected override void OnInitOrAmountChanged()
		{
			totalChance = (float)amount * chanceToStackPerAmount;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			int num = 0;
			if (ItemUtility.TryProc(dc.procCoefficient, totalChance))
			{
				if (chanceToStackPerAmount > 0f)
				{
					num = Mathf.FloorToInt(totalChance);
				}
				if (ItemUtility.TryProc(dc.procCoefficient, totalChance - (float)num))
				{
					num++;
				}
				dc.enemy.AddDebuff(EDebuff.Bloodmark, dc, 5f, num);
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public ItemUnstableTransfusion(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			chanceToStackPerAmount = 0.35f;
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("value1", $"+{chanceToStackPerAmount * 100f}%");
			dictionary.Add("bloodmark", LocalizationUtility.GetLocalizedString("DamageSources", EDebuff.Bloodmark.ToString()) ?? "");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

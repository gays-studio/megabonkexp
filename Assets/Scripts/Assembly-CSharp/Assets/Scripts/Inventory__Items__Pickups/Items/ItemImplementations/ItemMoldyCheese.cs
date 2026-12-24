using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemMoldyCheese : ItemBase
	{
		private float chanceToStackPerAmount = 0.4f;

		private float totalChance;

		private int procsSinceLastTick;

		public ItemMoldyCheese(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		protected override void OnInitOrAmountChanged()
		{
			totalChance = (float)amount * chanceToStackPerAmount;
		}

		public override void ProcOnHitEffects(DamageContainer dc)
		{
			if (totalChance <= 0f)
			{
				return;
			}
			int num = 0;
			if (chanceToStackPerAmount > 0f)
			{
				num = Mathf.FloorToInt(totalChance);
			}
			float num2 = totalChance - (float)num;
			if (num2 > 0f && ItemUtility.TryProc(dc.procCoefficient, num2))
			{
				num++;
			}
			if (num > 0)
			{
				dc.enemy.AddDebuff(EDebuff.Poison, dc, 5f, num);
				procsSinceLastTick += num;
			}
		}

		public override bool HasOnHitEffectProc()
		{
			return true;
		}

		public override void Init()
		{
		}

		public override void Cleanup()
		{
		}

		public override void Tick()
		{
			MyStats.AddValue(EMyStat.moldyCheeseProcs, procsSinceLastTick);
			procsSinceLastTick = 0;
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
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemGamerGoggles : ItemBase
	{
		private float maxDamagePerAmount = 1f;

		private float maxDamage;

		private float updateCooldown = 1f;

		private float nextUpdateTime;

		private float lastValue = -1f;

		protected override void OnInitOrAmountChanged()
		{
			maxDamage = (float)amount * maxDamagePerAmount;
		}

		public override void Tick()
		{
			if (MyTime.time < nextUpdateTime)
			{
				return;
			}
			nextUpdateTime = MyTime.time + updateCooldown;
			float num = (float)MyPlayer.Instance.inventory.playerHealth.GetCombinedHp() / (float)MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp();
			float num2 = 0f;
			if (num < 0.5f)
			{
				num2 = (0.5f - num) * 2f * maxDamage;
			}
			if (!(Mathf.Abs(lastValue - num2) < 0.02f))
			{
				SetStat(new StatModifier
				{
					stat = EStat.DamageMultiplier,
					modifyType = EStatModifyType.Addition,
					modification = num2
				});
				lastValue = num2;
			}
		}

		public ItemGamerGoggles(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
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
			return new Dictionary<string, object> { 
			{
				"stat1",
				EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? ""
			} };
		}
	}
}

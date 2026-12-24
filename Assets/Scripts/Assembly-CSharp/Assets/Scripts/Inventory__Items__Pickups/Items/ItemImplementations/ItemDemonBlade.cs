using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using UnityEngine;
using UnityEngine.Localization;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemDemonBlade : ItemBase
	{
		private float critChance = 0.01f;

		private float healChancePerStack = 0.25f;

		private float totalHealChance;

		protected override void OnInitOrAmountChanged()
		{
			totalHealChance = (float)amount * healChancePerStack;
			SetStat(new StatModifier
			{
				stat = EStat.CritChance,
				modifyType = EStatModifyType.Flat,
				modification = critChance
			});
		}

		private void OnEnemyDamaged(Enemy e, DamageContainer dc)
		{
			if (!dc.crit || !MyPlayer.Instance.inventory.playerHealth.CanLifesteal())
			{
				return;
			}
			float num = totalHealChance * dc.procCoefficient;
			int num2 = Mathf.FloorToInt(num);
			float num3 = num - (float)num2;
			if (MyRandom.random.NextDouble() < (double)num3)
			{
				num2++;
			}
			if (num2 > 0)
			{
				MyPlayer.Instance.inventory.playerHealth.Heal(num2);
			}
		}

		public ItemDemonBlade(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
		}

		public override void Init()
		{
			Enemy.A_Damage += OnEnemyDamaged;
		}

		public override void Cleanup()
		{
			Enemy.A_Damage -= OnEnemyDamaged;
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
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"value1",
					$"+{healChancePerStack * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemDemonicSoul : ItemBase
	{
		private static readonly float attackDamagePerStack = 0.001f;

		private int maxStacksPerAmount = Mathf.RoundToInt(1f / attackDamagePerStack);

		private int stacks;

		private int maxStacks;

		private int lastUsedStacks;

		private float nextUpdateTime;

		protected override void OnInitOrAmountChanged()
		{
			maxStacks = maxStacksPerAmount * amount;
			if (stacks > maxStacks)
			{
				stacks = maxStacks;
			}
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			if (stacks < maxStacks)
			{
				stacks = Mathf.Min(stacks + amount, maxStacks);
			}
		}

		public override void Tick()
		{
			if (MyTime.time >= nextUpdateTime)
			{
				nextUpdateTime = MyTime.time + 1f;
				if (stacks > lastUsedStacks)
				{
					SetStat(new StatModifier
					{
						stat = EStat.DamageMultiplier,
						modification = (float)stacks * attackDamagePerStack,
						modifyType = EStatModifyType.Addition
					});
					lastUsedStacks = stacks;
				}
			}
		}

		public override void Init()
		{
			Enemy.A_EnemyDied += OnEnemyDied;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyDied += OnEnemyDied;
		}

		public ItemDemonicSoul(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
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
					EnumUtility.EnumToReadable(EStat.DamageMultiplier) ?? ""
				},
				{
					"value1",
					$"{attackDamagePerStack * 100f}%"
				},
				{
					"value2",
					$"{100}%"
				}
			};
		}
	}
}

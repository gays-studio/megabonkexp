using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemDemonicBlood : ItemBase
	{
		private static readonly float hpPerStack = 0.5f;

		private int maxStacksPerAmount = Mathf.RoundToInt(100f / hpPerStack);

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
				stacks++;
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
						stat = EStat.MaxHealth,
						modification = (float)stacks * hpPerStack,
						modifyType = EStatModifyType.Flat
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

		public ItemDemonicBlood(ItemInventory itemInventoryRef)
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

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"stat1",
					EnumUtility.EnumToReadable(EStat.MaxHealth) ?? ""
				},
				{
					"value1",
					$"+{hpPerStack}"
				},
				{
					"value2",
					$"{maxStacksPerAmount}"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations
{
	public class ItemCowardsCloak : ItemBase
	{
		private float speedPerAmount = 0.05f;

		private float speedPerStack = 0.3f;

		private int maxStacks = 2;

		private int stacksPerAmount = 2;

		private float extraDurationPerAmount;

		private float stacksResetAtTime;

		private int stacks;

		protected override void OnInitOrAmountChanged()
		{
			RefreshStats();
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool shieldDamage)
		{
			if (dc.damage > 0f)
			{
				AddTemporaryStack();
			}
		}

		private void AddTemporaryStack()
		{
			if (stacks < maxStacks)
			{
				stacks++;
			}
			stacksResetAtTime = MyTime.time + 3f + ((float)amount * 0.5f - 1f);
			RefreshStats();
		}

		public override void Tick()
		{
			if (stacks > 0 && MyTime.time > stacksResetAtTime)
			{
				stacks = 0;
				RefreshStats();
			}
		}

		private void RefreshStats()
		{
			float modification = speedPerAmount * (float)amount;
			float num = (float)stacks * speedPerStack;
			SetStat(new StatModifier
			{
				stat = EStat.MoveSpeedMultiplier,
				modifyType = EStatModifyType.Flat,
				modification = modification
			});
			SetStat(new StatModifier
			{
				stat = EStat.MoveSpeedMultiplier,
				modifyType = EStatModifyType.Multiplication,
				modification = 1f + num
			});
		}

		public override void Init()
		{
			PlayerHealth.A_TakeDamage += OnDamage;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage += OnDamage;
		}

		public ItemCowardsCloak(ItemInventory itemInventoryRef)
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
					EnumUtility.EnumToReadable(EStat.MoveSpeedMultiplier) ?? ""
				},
				{
					"value1",
					$"+{speedPerAmount * 100f}%"
				}
			};
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

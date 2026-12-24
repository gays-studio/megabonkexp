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
	public class ItemPhantomShroud : ItemBase
	{
		private float evasionPerAmount;

		private float damageMultiplierBase;

		private float damageMultiplierPerAmount;

		private float speedAdditionBase;

		private float speedAdditionPerAmount;

		private float timeout;

		private float attackSpeedPerStack;

		private float damagePerStack;

		private int stacks;

		private int maxStacks;

		private bool hasEvaded;

		private float speedResetAtTime;

		private bool hasSpeed;

		protected override void OnInitOrAmountChanged()
		{
			maxStacks = 4 * amount;
			timeout = Mathf.Min(6f, (float)(amount - 1) * 0.5f + 3f);
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.Evasion,
				modifyType = EStatModifyType.Flat,
				modification = (float)amount * evasionPerAmount
			};
			SetStat(statModifier);
		}

		private void OnEvade(Enemy enemy)
		{
			hasEvaded = true;
			speedResetAtTime = MyTime.time + timeout;
			if (stacks < maxStacks)
			{
				stacks++;
			}
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.MoveSpeedMultiplier,
				modifyType = EStatModifyType.Addition,
				modification = (float)(amount - 1) * speedAdditionPerAmount + speedAdditionBase
			};
			SetStat(statModifier);
			StatModifier statModifier2 = new StatModifier
			{
				stat = EStat.DamageMultiplier,
				modifyType = EStatModifyType.Addition,
				modification = (float)stacks * damagePerStack
			};
			SetStat(statModifier2);
			StatModifier statModifier3 = new StatModifier
			{
				stat = EStat.AttackSpeed,
				modifyType = EStatModifyType.Addition,
				modification = (float)stacks * attackSpeedPerStack
			};
			SetStat(statModifier3);
			hasSpeed = true;
		}

		public override void Tick()
		{
			if (hasSpeed && MyTime.time > speedResetAtTime)
			{
				StatModifier statModifier = new StatModifier
				{
					stat = EStat.MoveSpeedMultiplier,
					modifyType = EStatModifyType.Addition,
					modification = 0f
				};
				SetStat(statModifier);
				StatModifier statModifier2 = new StatModifier
				{
					stat = EStat.DamageMultiplier,
					modifyType = EStatModifyType.Addition,
					modification = 0f
				};
				SetStat(statModifier2);
				StatModifier statModifier3 = new StatModifier
				{
					stat = EStat.AttackSpeed,
					modifyType = EStatModifyType.Addition,
					modification = 0f
				};
				SetStat(statModifier3);
				hasSpeed = false;
				stacks = 0;
			}
		}

		public override void PreAttack(DamageContainer dc, StatComponents itemAttackModifier)
		{
			if (hasEvaded)
			{
				hasEvaded = false;
				itemAttackModifier.AddMultiplier((float)(amount - 1) * damageMultiplierPerAmount + damageMultiplierBase);
			}
		}

		public override bool HasPreAttackProc()
		{
			return true;
		}

		public override void Init()
		{
			PlayerHealth.A_Evaded += OnEvade;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_Evaded -= OnEvade;
		}

		public ItemPhantomShroud(ItemInventory itemInventoryRef)
			: base(itemInventoryRef)
		{
			evasionPerAmount = 0.05f;
			damageMultiplierBase = 2f;
			damageMultiplierPerAmount = 0.5f;
			speedAdditionBase = 0.5f;
			speedAdditionPerAmount = 0.15f;
			timeout = 2f;
			attackSpeedPerStack = 0.25f;
			damagePerStack = 0.5f;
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
			dictionary.Add("value1", $"{damageMultiplierBase}x");
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.AttackSpeed) ?? "");
			dictionary.Add("stat2", EnumUtility.EnumToReadable(EStat.MoveSpeedMultiplier) ?? "");
			return localizedString.GetLocalizedString(dictionary);
		}
	}
}

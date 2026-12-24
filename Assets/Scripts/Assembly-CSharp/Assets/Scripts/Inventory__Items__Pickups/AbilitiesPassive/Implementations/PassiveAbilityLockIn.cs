using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.ConstantAttacks;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityLockIn : PassiveAbility
	{
		public int thornsPerLevel;

		private float maxDamage;

		private float maxDamagePerLevel;

		private float updateCooldown;

		private float nextUpdateTime;

		private float lastValue;

		public override void Init()
		{
			maxDamage = 1f;
			PlayerXp.A_LevelUp += OnLevelup;
			AegisAttack.A_Used += OnAegisChange;
			AegisAttack.A_Regen += OnAegisChange;
		}

		public override void Cleanup()
		{
			PlayerXp.A_LevelUp -= OnLevelup;
			AegisAttack.A_Used -= OnAegisChange;
			AegisAttack.A_Regen -= OnAegisChange;
		}

		private void OnAegisChange(int currentAmount)
		{
			StatModifier statModifier = new StatModifier
			{
				stat = EStat.AttackSpeed,
				modifyType = EStatModifyType.Addition,
				modification = ((currentAmount <= 0) ? 1.5f : 0f)
			};
			SetStat(statModifier);
		}

		public override void Tick()
		{
			if (!(MyTime.time < nextUpdateTime))
			{
				nextUpdateTime = MyTime.time + updateCooldown;
				int combinedHp = MyPlayer.Instance.inventory.playerHealth.GetCombinedHp();
				int combinedMaxHp = MyPlayer.Instance.inventory.playerHealth.GetCombinedMaxHp();
				float num = Mathf.Clamp01(1f - (float)combinedHp / (float)combinedMaxHp) * maxDamage;
				if (!(Mathf.Abs(lastValue - num) < 0.02f))
				{
					StatModifier statModifier = new StatModifier
					{
						stat = EStat.DamageMultiplier,
						modifyType = EStatModifyType.Addition,
						modification = num
					};
					SetStat(statModifier);
					lastValue = num;
				}
			}
		}

		private void OnLevelup(int level)
		{
			maxDamage = 1f + (float)level * maxDamagePerLevel;
			StatModifier statModifier = new StatModifier
			{
				modification = level * thornsPerLevel,
				stat = EStat.Thorns,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.LockIn;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.Thorns) ?? "");
			dictionary.Add("value1", $"{thornsPerLevel}");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityLockIn()
		{
			thornsPerLevel = 2;
			maxDamage = 1f;
			maxDamagePerLevel = 0.01f;
			updateCooldown = 1f;
			lastValue = -1f;
		}
	}
}

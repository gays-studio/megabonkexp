using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs.Implementations;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilitySpeedDemon : PassiveAbility
	{
		private float increaseInterval;

		private float increasePerInterval;

		private float speedIncrease;

		private float nextInterval;

		private float cap;

		private float updateStatsInterval;

		private float nextUpdateDamageTime;

		private float damagePerSpeedMultiplier;

		private float damagePerLevel;

		private int hitsToFullyResetSpeedMin;

		private int hitsToFullyResetSpeedMax;

		private int hitsToFullyResetSpeed;

		private int levelPerHitIncrease;

		public override void Init()
		{
			nextInterval = MyTime.time + increaseInterval;
			PlayerHealth.A_TakeDamage += OnDamage;
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Cleanup()
		{
			PlayerHealth.A_TakeDamage -= OnDamage;
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		public override void Tick()
		{
			if (CanTick())
			{
				TickSpeedIncrease();
				TickDamageIncrease();
			}
		}

		private void TickSpeedIncrease()
		{
			if (!(MyTime.time < nextInterval))
			{
				nextInterval = MyTime.time + increaseInterval;
				float num = speedIncrease;
				speedIncrease = Mathf.Clamp(speedIncrease + increasePerInterval, 0f, cap);
				if (speedIncrease != num)
				{
					StatModifier statModifier = new StatModifier
					{
						modification = 1f + speedIncrease,
						stat = EStat.MoveSpeedMultiplier,
						modifyType = EStatModifyType.Multiplication
					};
					SetStat(statModifier);
				}
			}
		}

		private void TickDamageIncrease()
		{
			if (!(MyTime.time < nextUpdateDamageTime))
			{
				nextUpdateDamageTime = MyTime.time + updateStatsInterval;
				float num = MyPlayer.Instance.playerMovement.GetSpeedHorizontal() * 0.75f / MyPlayer.Instance.playerMovement.movementValues.GetMaxSpeed();
				float stat = PlayerStats.GetStat(EStat.MoveSpeedMultiplier);
				float num2 = (stat - 1f) * damagePerSpeedMultiplier + damagePerLevel * (float)MyPlayer.Instance.inventory.GetCharacterLevel();
				StatModifier statModifier = new StatModifier
				{
					modification = num2 * Mathf.Clamp01(num),
					stat = EStat.DamageMultiplier,
					modifyType = EStatModifyType.Flat
				};
				SetStat(statModifier);
			}
		}

		private bool CanTick()
		{
			if (GameManager.Instance != null)
			{
				return !GameManager.Instance.isCrypt;
			}
			return false;
		}

		private void OnLevelup(int level)
		{
			int value = hitsToFullyResetSpeedMin + Mathf.FloorToInt((float)level / (float)levelPerHitIncrease);
			hitsToFullyResetSpeed = Mathf.Clamp(value, hitsToFullyResetSpeedMin, hitsToFullyResetSpeedMax);
		}

		private void OnDamage(PlayerHealth ph, DamageContainer dc, bool brokeShield)
		{
			if (!(dc.damageSource == "fallDamage") && !(dc.damageSource == DebuffPoison.poisonDamageSource) && !(dc.damageSource == ItemKevin.damageSource))
			{
				nextInterval = MyTime.time + increaseInterval;
				speedIncrease = Mathf.Max(0f, speedIncrease - cap / (float)hitsToFullyResetSpeed);
				StatModifier statModifier = new StatModifier
				{
					modification = 1f + speedIncrease,
					stat = EStat.MoveSpeedMultiplier,
					modifyType = EStatModifyType.Multiplication
				};
				SetStat(statModifier);
			}
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.SpeedDemon;
		}

		public PassiveAbilitySpeedDemon()
		{
			increaseInterval = 1f;
			increasePerInterval = 0.0085f;
			cap = 1.5f;
			updateStatsInterval = 0.25f;
			damagePerSpeedMultiplier = 0.5f;
			damagePerLevel = 0.0075f;
			hitsToFullyResetSpeedMin = 4;
			hitsToFullyResetSpeedMax = 15;
			hitsToFullyResetSpeed = 4;
			levelPerHitIncrease = 10;
		}
	}
}

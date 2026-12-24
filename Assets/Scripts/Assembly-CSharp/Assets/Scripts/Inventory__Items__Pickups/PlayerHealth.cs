using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups
{
	public class PlayerHealth
	{
		public static int maxMaxHp;

		public int hp;

		public int maxHp;

		public float overheal;

		public float maxOverheal;

		public float shield;

		public float maxShield;

		public static Action<PlayerHealth, DamageContainer, bool> A_TakeDamage;

		public static Action<PlayerHealth, float, bool> A_Heal;

		public static Action<PlayerHealth> A_MaxValuesChanged;

		public static Action<PlayerHealth> A_OverhealUpdate;

		public static Action A_CooldownOver;

		public static Action A_Died;

		public static Action<Enemy> A_Evaded;

		public static Action<DamageContainer, bool> A_CheckStopDamage;

		private float baseHp;

		private float baseShield;

		private string lvlHpMovingStatName;

		private float minFallDamageSpeed;

		private float maxFallDamageSpeed;

		public float fallDamageTakenAtTime;

		public const string fallDamageSource = "fallDamage";

		private const string externalDamageSource = "Enemy";

		public static Action A_StoppedDamage;

		public static Action A_DamagePlayerCalled;

		public static HashSet<string> selfDamageSources;

		public static string thornsDamageSource;

		private float shieldRechargeAtTime;

		private float shieldRegenCooldownTime;

		public const float damageCooldownTime = 0.15f;

		public static Action<Enemy, int> A_LifestealProc;

		private int lifestealHeal;

		public static Action<int> A_LifestealHealing;

		private float leftOverHeal;

		public const string healthRegenDamageSource = "HealthRegen";

		private float nextCheckDeadTime;

		private float checkDeadInterval;

		private float overhealRemovalFractionPerSecond;

		private float shieldHealingPerTick;

		private float shieldHealingValue;

		private float healingValue;

		private float healingTime;

		private float healInterval;

		private float healPerInterval;

		private float healingPerMinute;

		private int maxIntervalsPerMinute;

		private float damageCooldown;

		public PlayerHealth(PlayerStatsNew playerStats)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x225BB07) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225C306) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnPickup(Pickup pickup)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225C6F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnStatUpdate(EStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225CAD4) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnLevelUp(int lvl)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225CE8C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateRegenValues(float forceValue = 0f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225C183) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void OnPlayerLanded(float speed)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225D01E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UpdateMaxValues()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225CC11) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public void DamagePlayer(Enemy enemy, Vector3 direction, DcFlags flags = DcFlags.None)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x225D54C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void DamagePlayerExternal(float damage, float knockback, Vector3 direction, bool ignoreShield = false, string damageSource = "Enemy", DcFlags flags = DcFlags.None, EDamageEffect damageEffect = EDamageEffect.None, Enemy enemy = null)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x225D351) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Damage(DamageContainer dc, bool ignoreShield)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225D6F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckDamageCooldown(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225E279) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckShieldRecharge(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225E2E9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void KillPlayer()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x225E3E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool CheckStopDamage(DamageContainer dc, bool ignoreShield)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225DCC5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void UseAegis(DamageContainer dc, Color color, string text = "Block")
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225E542) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.PlayerHealth)}) and cannot be created as IL.");
		}

		public bool WillDamageKill(DamageContainer dc, bool ignoreShield)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225E994) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool WillDamageKill(float damage, bool ignoreShield)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x225E9E2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Evade(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225E70D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Retaliate(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225DFF3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetDamageCooldown()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225E3C6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x225EE12) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TryLifestealHit(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225EE8A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void ApplyLifesteal()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225F01F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public int Heal(float amount, bool allowOverheal = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225C783) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225F173) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckDead()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x225F702) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void UpdateHealthRegen()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x225CFD0) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public void PlayerDied()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x225E1E0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public bool IsDead()
		{
			throw new AnalysisFailedException("An action of type LessThanOrEqualRegisterSetAction at (0x225E484) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public bool CanTakeDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x225D664) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetCombinedHp()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225F78E) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public int GetCombinedMaxHp()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225F79E) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public float GetHpRatio()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225F7AE) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public bool DamageCooldown()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x225F772) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public bool CanHeal()
		{
			throw new AnalysisFailedException("An action of type LessThanRegisterSetAction at (0x225F096) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public bool CanLifesteal()
		{
			return true;
		}

		static PlayerHealth()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x225F83A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

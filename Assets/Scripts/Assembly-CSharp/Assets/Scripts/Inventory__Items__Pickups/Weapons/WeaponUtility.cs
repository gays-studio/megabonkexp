using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public static class WeaponUtility
	{
		public static Action<DamageContainer> A_CreateDamageContainerPreAttack;

		private static StatComponents itemModifier;

		private static DamageContainer weaponDc;

		private static DamageContainer otherDc;

		private static List<int> availableIndexes;

		public static DamageContainer GetDamageContainer(WeaponBase weaponBase, ProjectileBase projectile, Enemy enemy, Vector3 direction, float forceDamage = -1f)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2264702) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static DamageContainer GetDamageContainer(DamageContainer recycleDc, float baseDamage, float procCoefficient, string damageSourceName, Vector3 direction, Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x225EA49) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetWeaponDamage(WeaponBase weaponBase, float forceDamage)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2269F56) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetNewDamage(float baseDamage, StatComponents itemModifierStatComponents)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2269FD8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetDamage(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A0A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetDamage(float damage)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226A14C) is corrupt (Found null operand in Arguments: []) and cannot be created as IL.");
		}

		private static float GetDcCritMultiplier(float critChance, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269EA3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static float GetAttackSizeMultiplier(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22504F8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetAttackQuantity(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A168) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetProjectileBounces(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A208) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetProjectileSpeed(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A278) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetDuration(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A2E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetBurstInterval(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A395) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetWeaponCooldown(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22690E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetCritChance(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2269DDD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static float GetCritDamageMultiplier(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226A03D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static float GetKnockback(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2269D68) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetDamageProjectile(ProjectileBase projectile)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A477) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetWeaponRange(WeaponBase weaponBase)
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x226A587) is corrupt (Destination local has been stripped) and cannot be created as IL.");
		}

		public static int GetMaxProjectilesPoolSize(EWeapon weapon)
		{
			return 250;
		}

		public static int GetMaxProjectileHitsPoolSize(EWeapon weapon)
		{
			return 10;
		}

		public static int GetMaxProjectileDonePoolSize(EWeapon weapon)
		{
			return 10;
		}

		public static int GetMaxAttacksPoolSize(EWeapon weapon)
		{
			return 100;
		}

		public static void WeaponAttack(WeaponBase weapon)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22681D2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void LightningStrike(Enemy enemy, int bounces, DamageContainer dc, float bounceRange, float bounceProcCoefficient)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A63E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void ChainLightning(Enemy initialEnemy, int numBounces, float bounceRange, DamageContainer sourceDc, float bounceProcCoefficient)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226A942) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static WeaponUtility()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226AF5A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

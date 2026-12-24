using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityBullseye : PassiveAbility
	{
		private float critDamagePerLevel;

		public const int MAX_MARKERS = 20;

		private float markDuration;

		private float markCooldown;

		private float markReadyAtTime;

		private float explosionRadius;

		private float maxExplosionRadius;

		private float explosionDamage;

		private static float minCooldown;

		private static float maxCooldown;

		private float cooldownReductionPerLevel;

		private static Dictionary<Enemy, float> markedEnemies;

		public static string damageSource;

		private DamageContainer reuseDc;

		private bool isExplosionDamage;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22A8F25) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A94A3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A98EF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnStageStarted()
		{
			Reset();
		}

		private void OnEnemySpawned(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22A9980) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22A9D61) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnEnemyReleasedFromPool(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AA235) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22A9342) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static bool IsMarkedEnemy(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AA36A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
		}

		public override EPassive GetPassiveType()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22AA512) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.EPassive) and cannot be created as IL.");
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AA5A8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityBullseye()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8152) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static PassiveAbilityBullseye()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22AA735) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}
}

using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityZooma : PassiveAbility
	{
		private float chargePerMeter;

		private float checkInterval;

		private float nextCheckTime;

		private Vector3 lastPos;

		private float accumulatedCharge;

		private float attractionAddPerLevel;

		private DamageContainer reuseDc;

		private string damageSource;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B35E7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B3827) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B3A00) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnEnemyDamage(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B3AD8) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B3F2B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B4077) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Component, actually {'this' (function parameter, type Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations.PassiveAbilityZooma)}) and cannot be created as IL.");
		}

		public float GetProgress()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22B41C5) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Zap;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B4268) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityZooma()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A8D0E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

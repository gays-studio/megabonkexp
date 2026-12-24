using System;
using Assets.Scripts.Actors;
using Cpp2IlInjected;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityFlex : PassiveAbility
	{
		public static Action<bool> A_FlexReady;

		private static float cooldown;

		private static float minCooldown;

		private static float maxCooldown;

		private float cooldownReductionPerLevel;

		private float radius;

		private static float flexReadyAtTime;

		public float damagePerFlex;

		private int stacks;

		private bool canFlex;

		private DamageContainer reuseDc;

		private string damageSource;

		public override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AB9BF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22ABC63) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnLevelup(int level)
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x22ABEB0) is corrupt (FieldRead was null) and cannot be created as IL.");
		}

		public override void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22ABF90) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnCheckStopDamage(DamageContainer dc, bool shieldDamage)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AC0B9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetDamage()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22AC9EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetKnockback()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22ACA58) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void UseFlex()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22AC3F9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private bool HasFlex()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22AC2DE) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Flex;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22ACB25) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public PassiveAbilityFlex()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22A85AE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static PassiveAbilityFlex()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22ACCDC) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

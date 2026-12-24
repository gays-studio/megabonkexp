using System;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.ConstantAttacks
{
	public class AegisAttack : ConstantAttack
	{
		public RandomSfx shieldUseSfx;

		public RandomSfx shieldRegenSfx;

		public Transform renderer;

		public AegisRenderer aegisRenderer;

		public Transform[] particles;

		public ParticleSystem rootParticles;

		private bool isActive;

		private int currentAmount;

		private float minAegisCooldown;

		private float shieldReadyAtTime;

		public static Action<int> A_Used;

		public static Action<int> A_Regen;

		private float nextAmountTime;

		protected override void Init()
		{
			RegenShield();
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22E3F57) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void RegenShield()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E3EDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void AmplifyShield()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E4035) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void ResetNextAmountTime()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E423D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private int GetMaxShields()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E42AD) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void UseShield(Vector3 enemyFeetPosition)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E43C9) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public bool IsActive()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E4C63) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		protected override void OnWeaponStatUpdate(EStat stat, EWeapon weapon)
		{
		}

		protected override void OnStatUpdate(EStat stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22E4CB3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override float GetAuraRotationSpeed()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E4D58) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public AegisAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E4D60) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

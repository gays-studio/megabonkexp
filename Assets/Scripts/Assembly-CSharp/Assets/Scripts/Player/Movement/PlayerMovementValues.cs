using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Player.Movement
{
	public class PlayerMovementValues
	{
		private const float defaultMoveSpeed = 2700f;

		private const float defaultSwimSpeed = 10f;

		public const float defaultMaxSpeed = 10f;

		private const float defaultSlideForce = 200f;

		private const float defaultAirDeceleration = 0.003f;

		private const float defaultExtraGravity = 11f;

		private bool inited;

		private ECharacter currentCharacter;

		private float counterMovement;

		public float moveSpeed
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E9795) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float maxRunSpeed
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E97B5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float airDeceleration
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E97D5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float slideForce
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E97F5) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float extraGravity
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E9815) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		public float swimSpeed
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E9835) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private void Init(Rigidbody rb)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9858) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void CreateMovement(Rigidbody rb, ECharacter character)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E98A4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetCounterMovementMultiplier(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22E99E3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static float GetMoveSpeedMultiplier(ECharacter character)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E99D8) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public float GetCounterMovementMultiplier(FrictionModifier.EFrictionSurface surface)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9A62) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetSlowdownMultiplier(FrictionModifier.EFrictionSurface surface, ECharacter character)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9A83) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetMoveSpeed(FrictionModifier.EFrictionSurface surface, bool grounded)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E9ACF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public float GetGravity(Rigidbody rb, ECharacter character)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E9A1E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetMaxSpeed()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E9B43) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public float GetMaxSpeedNoMultiplier()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E9B55) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public PlayerMovementValues()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E9B6E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

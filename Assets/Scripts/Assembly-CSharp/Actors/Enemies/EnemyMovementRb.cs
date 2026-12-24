using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Cpp2IlInjected;
using UnityEngine;

namespace Actors.Enemies
{
	public class EnemyMovementRb : MonoBehaviour
	{
		public enum State
		{
			Normal = 0,
			Sucked = 1,
			Charmed = 2
		}

		public Enemy enemy;

		public Rigidbody rb;

		private float nextStepTime;

		private Vector3 offsetBias;

		private Vector3 desiredVelocity;

		private Quaternion desiredRotation;

		private float knockbackResetSpeed;

		private Vector3 knockbackVelocity;

		private float randomOffset;

		private float randomGroundedCheckOffset;

		public State state;

		private float flyingKnockupVel;

		private bool canRotate;

		private string ignoreTag;

		private bool isClimbing;

		private float nextClimbCheckTime;

		private float nextGroundedCheckTime;

		private float groundCheckInterval;

		private bool dashing;

		private float dashStopTime;

		private Vector3 dashDirection;

		private float dashSpeed;

		private bool isDashingWall;

		private HashSet<EDebuff> debuffs;

		private Vector3 baseVelocity;

		private const float baseRotationSpeed = 10f;

		private float rotationSpeed;

		private Vector3 flyingOffset;

		public float distanceToTarget;

		private bool isStationary;

		private float nextGetSpeedTime;

		private float getSpeedCooldown;

		private float storedSpeed;

		private static float knockbackConstant;

		private const float maxKnockback = 5f;

		private const float maxBossKnockback = 2.25f;

		private float maxKnockbackVelSqrBoss;

		private bool isBoss;

		private float knockbackResistance;

		private float lastFoundKnockbackResTime;

		private Transform suckTarget;

		private float totalSuckTime;

		private float totalSuckTimeMax;

		private float nextCheckDamageTime;

		public bool grounded
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2207B56) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2206213) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2206303) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Init()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22063B2) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void MyFixedUpdate()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2206768) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float TryClimbWall()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22073DA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void CheckGrounded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22078CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Vector3 GetTargetPosition()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2207A2C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void DashStart(Vector3 dir, float dashTime, float dashSpeed)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2207BBE) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Actors.Enemies.EnemyMovementRb)}) and cannot be created as IL.");
		}

		public void SetDashDirection(Vector3 dir)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2207D97) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void Dashing()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2207E26) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Actors.Enemies.EnemyMovementRb)}) and cannot be created as IL.");
		}

		public void StopDash()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2206720) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void StopMovement()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208618) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StartMovement()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2207D78) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void SetVelocity(Vector3 vel)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208674) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void TimescaleVelocity()
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2208839) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public void FindNextPosition()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2206CBB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void SetDesiredRotation(Vector3 targetPos)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208C7A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private float GetSpeed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208B81) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void MyUpdate()
		{
		}

		public void Pause(bool isPaused)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208CE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void KnockUp(float knockbackForce)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2208D58) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Actors.Enemies.EnemyMovementRb)}) and cannot be created as IL.");
		}

		public void Knockback(DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2208EDE) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Knockback(Vector3 dir, float knockback)
		{
			throw new AnalysisFailedException("An action of type EqualRegisterSetAction at (0x2208FA8) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public void Suck(Transform target)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2209275) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void StopSuck()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2206C20) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private bool CanFindNextPosition()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2206C88) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		private float GetNextStepTime(float distanceToTarget)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2208944) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
		}

		private float GetNextGroundCheckOffset(float distanceToTarget)
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2208AB7) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public EnemyMovementRb()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22092EB) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

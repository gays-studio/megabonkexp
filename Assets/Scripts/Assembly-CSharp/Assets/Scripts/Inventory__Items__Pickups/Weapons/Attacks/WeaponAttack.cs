using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks
{
	public class WeaponAttack : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStartAttack_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public WeaponAttack _003C_003E4__this;

			private float _003Ctimer_003E5__2;

			private int _003Cquantity_003E5__3;

			private float _003CburstInterval_003E5__4;

			private int _003Ci_003E5__5;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2270F84) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2270FD4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CStartAttack_003Ed__22(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2270CE0) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2270FA0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public GameObject prefabProjectile;

		public GameObject prefabMuzzle;

		public GameObject prefabHit;

		public WeaponBase weaponBase;

		protected MyPlayer player;

		private bool attackDone;

		public float projectileSizeMultiplier;

		public Action A_SpawnedProjectile;

		public static Action<ProjectileBase> A_SpawnedProjectileSuccessfully;

		private float expirationTime;

		private bool isAttacking;

		private int maxNumProjectilesWithoutInterval;

		private float timer;

		private int attackQuantity;

		private int attackQuantityCurrent;

		private float burstInterval;

		private static readonly WaitForEndOfFrame waitEndOfFrame;

		private EnemyScanContainer lastCheckSphere;

		private EnemyScanContainer reuseContainer;

		public bool lastWasSkip;

		private float muzzleCooldown;

		private AttackMuzzle muzzle;

		public void SetAttack(WeaponBase weaponBase, MyPlayer player)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226F91A) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void StartAttackNoCoroutine()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226F97F) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			FixedUpdateAttack();
		}

		private void FixedUpdateAttack()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x226FA67) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void StopAttackNoCoroutine()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x226FBFF) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CStartAttack_003Ed__22))]
		private IEnumerator StartAttack()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x226FCAD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected virtual void SpawnProjectile(int projectileIndex)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226FD9B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public float GetSize()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2270214) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public void ProjectileDone(ProjectileBase projectile)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227035A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ProjectileHit(Vector3 hitPos, Vector3 moveDir, bool hitEnemy, bool useSfx)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x226F024) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void SuccessfullySpawnedProjectile(ProjectileBase projectile)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22704A0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2270967) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void AttackTimeout()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2270A15) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private Vector3 GetProjectilePosition()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x227027F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private Quaternion GetProjectileRotation()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2270248) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public WeaponAttack()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2270ACA) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		static WeaponAttack()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2270C33) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

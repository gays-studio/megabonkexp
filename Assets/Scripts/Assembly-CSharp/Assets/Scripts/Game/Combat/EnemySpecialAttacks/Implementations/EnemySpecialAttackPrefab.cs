using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public abstract class EnemySpecialAttackPrefab : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CWaitForSecondsCustom_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float time;

			private float _003Ctimer_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E1084) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E10D4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CWaitForSecondsCustom_003Ed__18(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E0FD9) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E10A0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public GameObject attackEffectPrefab;

		public EEnemyAttack eAttack;

		protected Enemy enemy;

		protected CircleWarning circleWarning;

		private bool isActive;

		public EnemySpecialAttack specialAttack
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22E0804) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
				throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22E0814) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
			}
		}

		public void Set(EnemySpecialAttack attack, Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22E082A) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected abstract void Init();

		protected void CreateWarningSphere(Vector3 pos, Action completeAction)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E0899) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected bool CreateWarningHitscan(Vector3 pos, Vector3 dir, float distance, Action completeAction)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E098C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected GameObject GetEffectPrefab()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E0AB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E0B87) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E0CB7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected virtual void OnEnemyDied(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E0DCB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		protected void ReturnToPool()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22E0E18) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CWaitForSecondsCustom_003Ed__18))]
		protected IEnumerator WaitForSecondsCustom(float time)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22E0EB1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected DcFlags GetDamageFlags()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22E0F18) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

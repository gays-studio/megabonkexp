using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations
{
	public class EnemySpecialAttackFollowing : EnemySpecialAttackPrefab
	{
		[CompilerGenerated]
		private sealed class _003CDoAttack_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EnemySpecialAttackFollowing _003C_003E4__this;

			private int _003Ci_003E5__2;

			private float _003Celapsed_003E5__3;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C6154) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C61A4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CDoAttack_003Ed__5(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C5D32) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C6170) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public bool grounded;

		public bool predictive;

		public float delayBetweenHits;

		public int numHits;

		private int numSpawned;

		protected override void Init()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C5768) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CDoAttack_003Ed__5))]
		private IEnumerator DoAttack()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C588D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void SpawnHitEffect(Vector3 pos)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C5958) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public EnemySpecialAttackFollowing()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C5C20) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

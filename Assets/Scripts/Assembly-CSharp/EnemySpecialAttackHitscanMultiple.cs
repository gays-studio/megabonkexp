using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackHitscanMultiple : EnemySpecialAttackPrefab
{
	[CompilerGenerated]
	private sealed class _003CDoAttack_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemySpecialAttackHitscanMultiple _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C8A04) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C8A54) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoAttack_003Ed__7(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C8537) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C8A20) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public float delayBetweenAttacks;

	public int numToSpawn;

	private int numSpawned;

	public float maxRange;

	public Vector3 attackOffset;

	public float randomPositionRadius;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C7F37) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoAttack_003Ed__7))]
	private IEnumerator DoAttack()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C7FDD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SpawnHitEffect(Vector3 pos, Vector3 dir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C80B4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public EnemySpecialAttackHitscanMultiple()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C845E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

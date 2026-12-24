using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackManyRandom : EnemySpecialAttackPrefab
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public EnemySpecialAttackManyRandom _003C_003E4__this;

		public Vector3 playerPos;

		internal void _003CDoAttack_003Eb__0()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C8EFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CDoAttack_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemySpecialAttackManyRandom _003C_003E4__this;

		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

		private float _003Cstep_003E5__2;

		private int _003Ci_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C9954) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C99A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoAttack_003Ed__8(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C9028) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C9970) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public bool grounded;

	public bool predictive;

	public int circles;

	private int numToSpawn;

	private int numSpawned;

	public float delayBetweenCircles;

	public float margin;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C8A67) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoAttack_003Ed__8))]
	private IEnumerator DoAttack()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C8B0D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SpawnHitEffect(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C8BD8) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public EnemySpecialAttackManyRandom()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C8EC0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

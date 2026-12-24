using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Combat.EnemySpecialAttacks.Implementations;
using Cpp2IlInjected;
using UnityEngine;

public class EnemySpecialAttackPrefabMulti : EnemySpecialAttackPrefab
{
	[CompilerGenerated]
	private sealed class _003CDoAttack_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemySpecialAttackPrefabMulti _003C_003E4__this;

		private List<Vector3>[] _003CpositionsList_003E5__2;

		private int _003Ci_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22CA874) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22CA8C4) is corrupt (Return value is missing) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C9FC0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22CA890) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public bool grounded;

	public int numLines;

	public int degreesBetweenLines;

	public int numHits;

	public float hitsSpacingMultiplier;

	public float delayBetweenHits;

	private int numSpawned;

	protected override void Init()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C99B8) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoAttack_003Ed__7))]
	private IEnumerator DoAttack()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22C9ADD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void SpawnHitEffect(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C9BA6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public EnemySpecialAttackPrefabMulti()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C9E30) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

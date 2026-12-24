using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class InteractableBossSpawnerFinal : BaseInteractable
{
	[CompilerGenerated]
	private sealed class _003CDoLoadNextStage_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2304E94) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2304EE4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoLoadNextStage_003Ed__4(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2304D5E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2304EB0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	private bool done;

	public GameObject preventObjectsSpawningHere;

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2304B58) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2304B97) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoLoadNextStage_003Ed__4))]
	private IEnumerator DoLoadNextStage()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2304C57) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2304CE0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public InteractableBossSpawnerFinal()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2304CF0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

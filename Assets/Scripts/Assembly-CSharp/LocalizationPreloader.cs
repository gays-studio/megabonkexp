using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class LocalizationPreloader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadStringTablesCoroutine_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LocalizationPreloader _003C_003E4__this;

		private List<string>.Enumerator _003C_003E7__wrap1;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2341514) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2341564) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CLoadStringTablesCoroutine_003Ed__4(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2340FBA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23410A2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23414F0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2341530) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	private float startedLoadingTablesTime;

	public List<string> tableNamesToPreload;

	private float timeoutAtTime;

	private bool startedLoading;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2340A29) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CLoadStringTablesCoroutine_003Ed__4))]
	private IEnumerator LoadStringTablesCoroutine()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2340ADD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2340B62) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void LoadMain()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2340C01) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public LocalizationPreloader()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2340CFA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

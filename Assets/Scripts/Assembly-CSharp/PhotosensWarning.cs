using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class PhotosensWarning : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowWarning_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PhotosensWarning _003C_003E4__this;

		private float _003Ct_003E5__2;

		private float _003CfadeOverTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2361514) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2361564) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowWarning_003Ed__6(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23612A2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2361530) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public GameObject window;

	public CanvasGroup cg;

	public MyButton btn;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2360BAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2361013) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSavesLoaded()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2360D06) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowWarning_003Ed__6))]
	private IEnumerator ShowWarning()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23610BD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Confirm()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2361145) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransitionUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoTransition_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TransitionUI _003C_003E4__this;

		public float newTransitionTime;

		public float delay;

		public Action action;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B2754) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B27A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoTransition_003Ed__13(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x21B254E) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B2770) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CEndTransition_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TransitionUI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B28D4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B2924) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CEndTransition_003Ed__15(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21B27F5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B28F0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public RawImage overlay;

	private float transitionTime;

	public static TransitionUI Instance;

	public bool isTransitioning;

	public static Action A_transitionEnd;

	public static Action A_transitionStart;

	public static Action A_MapTransitionStart;

	private string sceneMainMenuName;

	private float fadeInTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B1BAB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B1D25) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void LoadMenu()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21B1E54) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void StartLoadingMap(string mapName)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B1EF7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void StartTransition(Action action, float transitionTime = 0.5f, float delay = 0.5f)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B2351) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoTransition_003Ed__13))]
	private IEnumerator DoTransition(Action action, float newTransitionTime, float delay = 0.5f)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B22A1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CEndTransition_003Ed__15))]
	private IEnumerator EndTransition()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21B1E0D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void StopTransition()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B2410) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public bool IsTransitioning()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B2423) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void OnNewSceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
	}

	public float GetTransitionTime()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21B2445) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public TransitionUI()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21B2470) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

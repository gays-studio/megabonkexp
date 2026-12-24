using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class LoadingScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadSceneAsync_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoadingScreen _003C_003E4__this;

		private string _003CsceneToLoad_003E5__2;

		private AsyncOperation _003CasyncLoad_003E5__3;

		private float _003Ctimer_003E5__4;

		private float _003Ctimeout_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A2C34) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A2C84) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CLoadSceneAsync_003Ed__8(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A28A3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A2C50) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	private static string sceneName;

	private static string finalMapName;

	public Transform loadingBar;

	public TextMeshProUGUI t_loading;

	public static bool isLoading;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A2410) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A256B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A25DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CLoadSceneAsync_003Ed__8))]
	private IEnumerator LoadSceneAsync()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A250D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static void LoadInstant()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A26E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static LoadingScreen()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23A280D) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}

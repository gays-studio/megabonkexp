using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ConfigWarning : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowWarningCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ConfigWarning _003C_003E4__this;

		public string filepath;

		public string e;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235FD34) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235FD84) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowWarningCoroutine_003Ed__12(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235FAFB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235FD50) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public GameObject overlay;

	public TextMeshProUGUI t_warning;

	public TextSizer textSizer;

	private string configFilePath;

	public static ConfigWarning Instance;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F217) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void OpenFile()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F286) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void RefreshFile()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F2C1) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type ConfigWarning)}) and cannot be created as IL.");
	}

	public void LoadBackup()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F3A1) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type ConfigWarning)}) and cannot be created as IL.");
	}

	public void ResetFile()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F51E) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void IgnoreWarning()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235F76B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public void ShowWarning(string e, string filePath)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2359974) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowWarningCoroutine_003Ed__12))]
	private IEnumerator ShowWarningCoroutine(string e, string filepath)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235F817) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void HideWarning()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235F358) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

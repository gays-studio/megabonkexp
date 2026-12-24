using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class LanguageStartup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSetLanguageCoroutine_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A0704) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A0754) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CSetLanguageCoroutine_003Ed__3(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A067A) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A0720) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239F143) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239F443) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSavesLoaded()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239F201) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CSetLanguageCoroutine_003Ed__3))]
	private IEnumerator SetLanguageCoroutine()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239F827) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private static void CheckSteamLanguage()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239F4E2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void SetSystemLanguage()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A01C2) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void SetLocale(string loc)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239FED0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private static string MapSteamLangToLocale(string steamLang)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239FA40) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private static string MapSystemLangToLocale(SystemLanguage lang)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23A05BF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

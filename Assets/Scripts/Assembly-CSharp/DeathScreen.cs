using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoTransition_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DeathScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2379664) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23796B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoTransition_003Ed__29(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23792F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2379680) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public DeathScreenBlocksUI blocksUi;

	public GameObject deadUiWindow;

	public GameObject statsWindow;

	public GameObject background;

	public GameObject leaderboardsWindow;

	public GameObject victoryScreen;

	public UiAnimation t_dead;

	public UiAnimation b_continue;

	public AudioSource audio;

	public RawImage playerOnlyRender;

	public CanvasGroup canvasGroup;

	private float fadeInTime;

	private float fadeTimer;

	private bool hasNewRecord;

	private bool tierVictory;

	public GameObject restartBtn;

	public int newRecordRank
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23786F6) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public string newRecordLbName
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2378717) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2378727) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23787A4) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2378A1A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnLeaderboardScoreUploaded(string lbName, int rank)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378BDA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnBossDefeated(bool canSpawnPortal)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378CDE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void PlayAudio()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378D38) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartDeathScreen()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2378D7D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoTransition_003Ed__29))]
	private IEnumerator DoTransition()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2378DFD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2378E71) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ShowLeaderboard()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2379018) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void HideVictoryScreen()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237903B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ShowStats()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2379093) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToMenu()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23791F9) is corrupt (Mismatched instance parameter. Expecting an instance of TransitionUI, actually {'this' (function parameter, type DeathScreen)}) and cannot be created as IL.");
	}

	public void Restart()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x237922B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

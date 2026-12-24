using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CAnimateNewButtons_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

		public List<GameObject> objects;

		private List<GameObject>.Enumerator _003C_003E7__wrap1;

		private GameObject _003Co_003E5__3;

		private float _003CscaleTime_003E5__4;

		private float _003Ctimer_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A7054) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23A70A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateNewButtons_003Ed__15(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23A6704) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23A6818) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A7030) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A7070) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public static Action A_MenuOpened;

	public MenuCamera menuCamera;

	public GameObject btnUnlocks;

	public GameObject btnQuests;

	public GameObject btnShop;

	public GameObject leaderboards;

	public GameObject quickQuests;

	public MyButton btnPlay;

	private bool isAnimating;

	public GameObject blockRaycastOverlay;

	public GameObject newButtonParticles;

	public MapSelectionUi mapSelectionUi;

	public GameObject tabMenu;

	public GameObject tabCharacters;

	public GameObject tabMaps;

	public GameObject tabShop;

	public GameObject tabUnlocks;

	public GameObject tabLogs;

	public GameObject settings;

	public GameObject credits;

	public GameObject quests;

	public GameObject leaderboardsFull;

	private GameObject currentTab;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23A44D4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A45E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A4685) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshButtons()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A48DA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateNewButtons_003Ed__15))]
	private IEnumerator AnimateNewButtons(List<GameObject> objects)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A5FB1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void GoToMenu()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A602C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToCharacterSelection()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A60FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToMapSelection()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A616E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToShop()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A61CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToCredits()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A622E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToUnlocks()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A628E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToQuests()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A62EE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToLogs()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A634E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToSettings()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A63AE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GoToLeaderboards()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A640E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetWindow(GameObject tabWindow)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A6097) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ExitGame()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A6512) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class StatsUi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedRebuild_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public StatsUi _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x238CF44) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x238CF94) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDelayedRebuild_003Ed__10(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238CEAA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238CF60) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public Transform rootTransformToRefresh;

	public GameObject entryPrefab;

	public GameObject spacerPrefab;

	private List<StatEntry> entries;

	private int[] spacers;

	private List<EStat> statsToShow;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238BA42) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238BB52) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnEnable()
	{
		Refresh();
	}

	private void OnStatUpdate(EStat stat)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238BDC6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x238BE9F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x238BC84) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDelayedRebuild_003Ed__10))]
	private IEnumerator DelayedRebuild()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238C2AD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static string FormatStat(EStat stat, float value)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x238B923) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public StatsUi()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x238C377) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}

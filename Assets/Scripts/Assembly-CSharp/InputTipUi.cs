using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Utility.Controllers;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class InputTipUi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowTip_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InputTipUi _003C_003E4__this;

		public InputTip inputTip;

		private float _003Ct_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x236C454) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x236C4A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowTip_003Ed__17(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x236BDB7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236C470) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public MyGlyphDisplay glyphContainer;

	public TextMeshProUGUI t_tip;

	public CanvasGroup group;

	public AudioSource audio;

	private Vector3 defaultPosition;

	private string currentAction;

	private float timeout;

	private float fadeTime;

	private float delay;

	private bool isShowingTip;

	private bool skipping;

	private Queue<InputTip> tipQueue;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236AEDB) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236B0E6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void SetTip(string tip, string action, float extraDelay = 0f)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236B255) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236B3D6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SkipTip()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236B7C1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowTip_003Ed__17))]
	private IEnumerator ShowTip(InputTip inputTip)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236B771) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnWeaponAdded(WeaponBase weaponBase)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236B891) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnRunStarted()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236B9CA) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InputTipUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x236BD0D) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VictoryScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowNewItem_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VictoryScreen _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239B7E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239B834) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowNewItem_003Ed__27(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239B3D9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239B800) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public GameObject content;

	public RawImage background;

	public RawImage itemDisplay;

	public TextMeshProUGUI itemNameText;

	public TextMeshProUGUI extraText;

	public TextMeshProUGUI t_score;

	public ParticleSystem ps;

	public GameObject btnContinue;

	public GameObject coinFx;

	public UiAnimation buttonAnimation;

	private float fadeInTime;

	private float fadeOutTime;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha;

	private float yRotation;

	public AudioSource silverSfx;

	public AudioSource silverSfxFinish;

	private float animatorTime;

	private float animatorSpeed;

	public AudioSource sfx;

	private bool silverStarted;

	private int maxSilver;

	private float silverTimer;

	private float silverAnimateTime;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239A416) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		Animate();
	}

	private Color GetBackgroundColor()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239A64B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Animate()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x239A813) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	private void FinishSilverCounter()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239B071) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.AudioSource, actually {'this' (function parameter, type VictoryScreen)}) and cannot be created as IL.");
	}

	private void ShowButton()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x239B20C) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type VictoryScreen)}) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowNewItem_003Ed__27))]
	private IEnumerator ShowNewItem()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239A73D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public VictoryScreen()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x239B2BF) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChallengeCompletedUi : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStartAnimate_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChallengeCompletedUi _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2376994) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23769E4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CStartAnimate_003Ed__24(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x2376714) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23769B0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public AudioSource sfx;

	public GameObject content;

	public GameObject text;

	public GameObject challengeBox;

	public TextMeshProUGUI t_header;

	public TextMeshProUGUI t_description;

	public TextSizer textSizer;

	public CanvasGroup canvasGroup;

	public GameObject particles;

	public RawImage shadow;

	private float fadeInTime;

	private float fadeOutTime;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha;

	private float animatorTime;

	private float animatorSpeed;

	public Image background;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2375FF3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2376123) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Test()
	{
	}

	private void OnAchievementUnlocked(ChallengeData challenge)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23761F7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		Animate();
	}

	private void Animate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2376367) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type ChallengeCompletedUi)}) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CStartAnimate_003Ed__24))]
	private IEnumerator StartAnimate()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23762DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public ChallengeCompletedUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237669E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

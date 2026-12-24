using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Other;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class MapTitle : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTypeDescription_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MapTitle _003C_003E4__this;

		private string _003Cdescription_003E5__2;

		private int _003Ci_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2370AC4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2370B14) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CTypeDescription_003Ed__22(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23708DA) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2370AE0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	private float delay;

	private float visibleTime;

	private float fadeTime;

	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_tier;

	public CanvasGroup titleCanvasGroup;

	private float alphaTimer;

	public StageData testStage;

	public LocalizedString cryptTitle;

	public LocalizedString cryptDesc;

	private bool started;

	private RunConfig runConfig;

	private int numTimesShowed;

	private float totalTimer;

	private bool hasPlayedSfx;

	private bool isFading;

	private bool isTyping;

	private int numDescriptionsShowed;

	public AudioSource textSfx;

	public RandomSfx letterSfx;

	private bool done;

	public void StartAnimation()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236F931) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetGraveyardText()
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x236FBDE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetMapText()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236FD01) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23701AF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CTypeDescription_003Ed__22))]
	private IEnumerator TypeDescription()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23705BD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private string GetTitle()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x236FEC9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private string GetDescription()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2370645) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public MapTitle()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x237086E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

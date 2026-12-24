using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementPopup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowAchievements_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AchievementPopup _003C_003E4__this;

		private float _003Ct_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235F154) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235F1A4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowAchievements_003Ed__14(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x235ED1C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235F170) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public RectTransform content;

	public RawImage icon;

	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public RandomSfx sfx;

	private Queue<MyAchievement> queue;

	private bool isAnimating;

	private float contentHeight;

	private float moveTime;

	private float stayTime;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235E8B3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235E9E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235EAAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnAchievementUnlocked(MyAchievement achievement)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235EB10) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowAchievements_003Ed__14))]
	private IEnumerator ShowAchievements()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235EBCD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public AchievementPopup()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235EC69) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

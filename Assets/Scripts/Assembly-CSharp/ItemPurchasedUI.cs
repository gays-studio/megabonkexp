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

public class ItemPurchasedUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CShowNewItem_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ItemPurchasedUI _003C_003E4__this;

		public UnlockableBase unlockable;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239ED74) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239EDC4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowNewItem_003Ed__24(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239EA4F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239ED90) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CShowNewItem_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ItemPurchasedUI _003C_003E4__this;

		public MyAchievement achievement;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239F074) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x239F0C4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CShowNewItem_003Ed__25(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239EE3B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239F090) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public GameObject content;

	public RawImage background;

	public RawImage itemDisplay;

	public TextMeshProUGUI itemNameText;

	public TextMeshProUGUI extraText;

	public ParticleSystem ps;

	private bool hasClaimedAchievement;

	private float fadeInTime;

	private float fadeOutTime;

	private float cardDesiredScale;

	private float textDesiredScale;

	private float desiredAlpha;

	private float yRotation;

	private float animatorTime;

	private float animatorSpeed;

	public AudioSource sfx;

	public Texture silverIcon;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239DDFA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239E0EA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnSkinPurchased(SkinData skinData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239E361) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnItemPurchased(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239E471) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnAchievementClaimed(MyAchievement achievement)
	{
	}

	private void Update()
	{
		Animate();
	}

	private void Test()
	{
	}

	private void Animate()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x239E53C) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowNewItem_003Ed__24))]
	private IEnumerator ShowNewItem(UnlockableBase unlockable)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239E3F1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CShowNewItem_003Ed__25))]
	private IEnumerator ShowNewItem(MyAchievement achievement)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x239E8D1) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Close()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x239E952) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ItemPurchasedUI()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x239E99C) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

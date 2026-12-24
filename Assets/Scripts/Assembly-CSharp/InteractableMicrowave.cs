using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class InteractableMicrowave : BaseInteractable
{
	[CompilerGenerated]
	private sealed class _003CCookItem_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public InteractableMicrowave _003C_003E4__this;

		public EItem itemToCreate;

		private float _003Ctimer_003E5__2;

		private float _003CcookTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23099F4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2309A44) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CCookItem_003Ed__36(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2309251) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2309A10) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public Material matCommon;

	public Material matRare;

	public Material matEpic;

	public Material matLegendary;

	public Renderer meshRenderer;

	public static InteractableMicrowave currentlyInteracting;

	public Animator animator;

	public AudioSource sfxStart;

	public AudioSource sfxFinish;

	public GameObject particles;

	public GameObject explosion;

	public RawImage itemIcon;

	public Transform microwaveCenterTransform;

	public GameObject exclamationMark;

	public GameObject progressBar;

	public GameObject minimapIcon;

	public GameObject cookingParticles;

	public RawImage progressBarProgress;

	public static Action<EItem> A_Used;

	public static Action A_Exploded;

	private float readyAtTime;

	private bool hasItem;

	private EItem newItem;

	public static string debugName;

	public EItemRarity rarity
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2308356) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public int usesLeft
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2308376) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public bool isCooking
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2308396) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x23083F6) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	public override bool Interact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23085BF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void UseMicrowave(EItem eItemToCreate)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2308B9C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CCookItem_003Ed__36))]
	private IEnumerator CookItem(EItem itemToCreate)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2308C70) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private float GetCookTime()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2308CF4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	private void Explode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2308D40) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type InteractableMicrowave)}) and cannot be created as IL.");
	}

	public override bool CanInteract()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2308E09) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetInteractString()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2308F1E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetPrice()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2308A3A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private int GetUses(EItemRarity itemRarity)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23084C0) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public override bool ShowInDebug()
	{
		return true;
	}

	public override string GetDebugName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230906B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public InteractableMicrowave()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23090C0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	static InteractableMicrowave()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2309118) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}
}

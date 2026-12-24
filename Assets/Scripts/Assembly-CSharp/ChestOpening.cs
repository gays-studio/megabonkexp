using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

public class ChestOpening : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CAnimateEffects_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChestOpening _003C_003E4__this;

		public ItemData itemData;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2187B84) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2187BD4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateEffects_003Ed__54(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x2187659) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2187BA0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	[CompilerGenerated]
	private sealed class _003CAnimateOpening_003Ed__48 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChestOpening _003C_003E4__this;

		public ItemData itemData;

		private float _003Ctimer_003E5__2;

		private float _003CwaitTime_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21883B4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2188404) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateOpening_003Ed__48(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x2187C6D) is corrupt (Local il2cppMethodInfo is a function parameter but is missing its parameter definition) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21883D0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public SkinnedMeshRenderer chestRenderer;

	public Animator chestAnimator;

	public AudioSource sfxOpen;

	public AudioSource sfxBuildup;

	public AudioSource sfxBuildupIntro;

	private bool spinning;

	private bool opened;

	public AudioClip buildupCommon;

	public AudioClip buildupRare;

	public AudioClip buildupEpic;

	public AudioClip buildupLegendary;

	public AudioClip skipCommon;

	public AudioClip skipRare;

	public AudioClip skipEpic;

	public AudioClip skipLegendary;

	public GameObject backgroundParticles;

	public ParticleSystem itemShine;

	public ParticleSystem backgroundGlow;

	public ParticleSystem[] psChestEmission;

	public GameObject particlesCoinsParent;

	public Mesh meshNormal;

	public Mesh meshFree;

	public Mesh meshEvil;

	public Material matNormal;

	public Material matFree;

	public Material matEvil;

	public Material matFreeCrypt;

	public Material matGhost;

	public Camera cam;

	public static Action<ItemData> A_ChestFinished;

	private ItemData itemData;

	private List<ItemData> rollingItems;

	public RawImage itemIcon;

	private int index;

	private const float updateRate = 0.06f;

	private float nextIconUpdate;

	private Vector3 desiredPosition;

	public GameObject fxCommon;

	public GameObject fxRare;

	public GameObject fxEpic;

	public GameObject fxLegendary;

	public GameObject fxCorrupted;

	public GameObject fxFinal;

	public Texture[] testSpinTextures;

	private bool canSkip;

	private bool skipped;

	private float desiredFov;

	private float defaultFov;

	private float timeBetweenTiers;

	public void SetChest(EChest chestType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218684A) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SetRender(EChest chest)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x21869B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void OpenChest(ItemData itemData)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2186B89) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2186ED4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateOpening_003Ed__48))]
	private IEnumerator AnimateOpening(ItemData itemData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2186E31) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateEffects_003Ed__54))]
	private IEnumerator AnimateEffects(ItemData itemData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2187451) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public ChestOpening()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21874D1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

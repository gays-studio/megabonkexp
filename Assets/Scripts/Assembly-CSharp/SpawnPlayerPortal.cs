using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

public class SpawnPlayerPortal : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDoPortal_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SpawnPlayerPortal _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x218BBF4) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x218BC44) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CDoPortal_003Ed__12(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x218B406) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x218BC10) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public AudioSource audioOpen;

	public AudioSource audioLoop;

	public AudioSource audioClose;

	public AudioSource audioPassing;

	public GameObject blockObjectSpawns;

	public Transform portalRender;

	private Vector3 portalScale;

	public ParticleSystem passingFx;

	public static Action A_PortalOpen;

	public static Action A_PortalClosed;

	private bool movePlayer;

	private float moveTime;

	private float moveTimer;

	private Vector3 playerStartPosition;

	private Vector3 desiredPosition;

	private float openTime;

	private float scaleTimer;

	private bool open;

	public void StartPortal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218A909) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool CanSkipPortalAnimation()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218AEDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CDoPortal_003Ed__12))]
	private IEnumerator DoPortal()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x218AF8D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void PassShake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x218B004) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (3)) and cannot be created as IL.");
	}

	private void MovePlayer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218B046) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218B16E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ClosePortal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218B338) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public SpawnPlayerPortal()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218B350) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

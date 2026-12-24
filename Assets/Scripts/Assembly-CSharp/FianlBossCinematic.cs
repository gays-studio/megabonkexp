using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using MilkShake;
using UnityEngine;

public class FianlBossCinematic : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CAnimateCinematic_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FianlBossCinematic _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D1F14) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22D1F64) is corrupt (Return value is missing) and cannot be created as IL.");
			}
		}

		[DebuggerHidden]
		public _003CAnimateCinematic_003Ed__14(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x22D16FC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D1F30) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}

	public bool skipIntro;

	public MapGenerationFinalBoss mapGeneration;

	public Transform cameraCircling;

	public Camera cameraCirclingCamera;

	public FinalFightController finalFightController;

	public GameObject meteor;

	public ShakePreset impactShake;

	public Shaker shaker;

	private float cameraRotationSpeed;

	private float fovSpeed;

	private float desiredFov;

	private Transform target;

	public GameObject finalPortal;

	public void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D1098) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D1282) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	[IteratorStateMachine(typeof(_003CAnimateCinematic_003Ed__14))]
	private IEnumerator AnimateCinematic()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22D11DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Impact()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D100B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnStageBossDied(bool idk)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D1388) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void SpawnPortal()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D1398) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D13E7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public FianlBossCinematic()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D1670) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

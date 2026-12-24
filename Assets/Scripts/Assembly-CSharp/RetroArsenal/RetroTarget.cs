using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroTarget : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CRespawn_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RetroTarget _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F9604) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F9654) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CRespawn_003Ed__14(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F957D) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F9620) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		[CompilerGenerated]
		private sealed class _003CSquashAndStretch_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RetroTarget _003C_003E4__this;

			private float _003CtimeElapsed_003E5__2;

			private Vector3 _003CstartScale_003E5__3;

			private Vector3 _003CendScale_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F99D4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F9A24) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CSquashAndStretch_003Ed__16(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x22F967B) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F99F0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public TargetEffects effects;

		[Header("General Settings")]
		public int hitsToDestroy;

		public float respawnTime;

		[Header("Squash & Stretch")]
		public bool enableSquashAndStretch;

		public float duration;

		public Vector3 squashScale;

		public Vector3 stretchScale;

		private Renderer targetRenderer;

		private Collider targetCollider;

		private AudioSource audioSource;

		private int currentHits;

		private Vector3 originalScale;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F8ED5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void SpawnTarget()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F8FAA) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Renderer, actually {'this' (function parameter, type RetroArsenal.RetroTarget)}) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CRespawn_003Ed__14))]
		private IEnumerator Respawn()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F916D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void OnHit()
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22F7F0A) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CSquashAndStretch_003Ed__16))]
		private IEnumerator SquashAndStretch()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F949D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void DestroyTarget()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F9223) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public RetroTarget()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F950E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

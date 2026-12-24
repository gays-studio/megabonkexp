using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace RetroArsenal
{
	public class RetroLoopScript : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CEffectLoop_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RetroLoopScript _003C_003E4__this;

			private GameObject _003CeffectPlayer_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F6E94) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F6EE4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CEffectLoop_003Ed__7(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F6BE8) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F6EB0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public GameObject chosenEffect;

		public float loopTimeLimit;

		[Header("Spawn options")]
		public bool disableLights;

		public bool disableSound;

		public float spawnScale;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F6A70) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void PlayEffect()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F6AB0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CEffectLoop_003Ed__7))]
		private IEnumerator EffectLoop()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F6AED) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public RetroLoopScript()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F6B50) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

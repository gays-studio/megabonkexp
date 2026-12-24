using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.UI;

namespace RetroArsenal
{
	public class RetroEffectCycler : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CEffectLoop_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public RetroEffectCycler _003C_003E4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F4AE4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22F4B34) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CEffectLoop_003Ed__15(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F47B0) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F4B00) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public List<GameObject> listOfEffects;

		private int effectIndex;

		[Header("Spawn Settings")]
		[SerializeField]
		[Space(10f)]
		public float loopLength;

		public float startDelay;

		public bool disableLights;

		public bool disableSound;

		public bool autoMode;

		[Header("UI Elements")]
		public Text effectNameText;

		private GameObject currentEffect;

		private void Start()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F4312) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void PlayEffect()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F437D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void NextEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F45B7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void PreviousEffect()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22F469E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void ToggleAutoMode()
		{
			UpdateEffectUI();
		}

		private void RestartEffect()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F4631) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CEffectLoop_003Ed__15))]
		private IEnumerator EffectLoop()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22F43FD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void UpdateEffectUI()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22F44B3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Update()
		{
		}

		public RetroEffectCycler()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22F470E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

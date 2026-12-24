using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.UI.HUD
{
	public class ObjectiveUi : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAnimateObjective_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ObjectiveUi _003C_003E4__this;

			public LocalizedString objective;

			public bool canComplete;

			public EObjective eObjective;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22180C4) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2218114) is corrupt (Return value is missing) and cannot be created as IL.");
				}
			}

			[DebuggerHidden]
			public _003CAnimateObjective_003Ed__20(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2217F83) is corrupt (One of the arguments is null) and cannot be created as IL.");
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22180E0) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
			}
		}

		public GameObject objectivePrefab;

		private ObjectivePrefabUi currentObjective;

		public AudioSource a_new;

		public AudioSource a_complete;

		public LocalizedString findBoss;

		public LocalizedString defeatBoss;

		public LocalizedString defeatBossFinal;

		public LocalizedString survive;

		public LocalizedString enterPortal;

		public LocalizedString graveyardCryptEscape;

		public LocalizedString graveyardCryptKeys;

		public LocalizedString graveyardFindCrypt;

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2217196) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2217506) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22177E1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void FirstObjective()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2217901) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void GraveyardKeys()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217B2E) is corrupt (Method is non-static but don't have an instance) and cannot be created as IL.");
		}

		private void FinalBossObjective()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217B4B) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.HUD.ObjectiveUi, actually {'local1' (type System.Int32)}) and cannot be created as IL.");
		}

		public void AddObjective(LocalizedString localizedString, bool canComplete, EObjective eObjective = EObjective.Generic)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217A63) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public void CompleteCurrentObjective()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217C37) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		[IteratorStateMachine(typeof(_003CAnimateObjective_003Ed__20))]
		private IEnumerator AnimateObjective(LocalizedString objective, bool canComplete, EObjective eObjective)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2217B8A) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void OnBossSpawned()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217CBB) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.HUD.ObjectiveUi, actually {'local1' (type System.Int32)}) and cannot be created as IL.");
		}

		private void OnBossDefeated(bool isOpeningPortal)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2217CCB) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.HUD.ObjectiveUi, actually {'local2' (type System.Int32)}) and cannot be created as IL.");
		}

		private void OnStageBossDied()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2217CF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnItemAdded(EItem eItem)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2217DC7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

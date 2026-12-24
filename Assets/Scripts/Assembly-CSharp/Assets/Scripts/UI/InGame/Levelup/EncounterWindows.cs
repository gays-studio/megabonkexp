using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.UI.InGame.Levelup
{
	public class EncounterWindows : MonoBehaviour
	{
		public BaseEncounterWindow levelupScreen;

		public BaseEncounterWindow genericEncounterWindow;

		public BaseEncounterWindow chestWindow;

		public BaseEncounterWindow itemPickWindow;

		public BaseEncounterWindow microwaveWindow;

		private BaseEncounterWindow activeEncounterWindow;

		private Queue<EEncounter> rewardQueue;

		private bool closedEncounterThisFrame;

		private static List<EEncounter> nextMapQueue;

		public static Action A_WindowOpened;

		public static Action A_WindowClosed;

		public int currentLevel;

		public bool encounterInProgress
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2213063) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2213159) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22134E9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnGameOver()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22137EB) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void OnPortalClosed()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22138D5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool QueueEncountersForNextMap()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2213C1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool HasEncounter()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2213C86) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddEncounter(EEncounter rewardWindowType)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2213A96) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void RewardFinished()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2213EE5) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void PopReward()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2213D38) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void OnInventoryInitialized(PlayerInventory inventory)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22140F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void LateUpdate()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2214110) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2214141) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnLevelUp(int level)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2214249) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private bool IsPlayerMaxed()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x221400F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public EncounterWindows()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22144C9) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static EncounterWindows()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x221454F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Managers;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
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

		public bool encounterInProgress { get; private set; }

		private void Awake()
		{
			PlayerXp.A_LevelUp = (Action<int>)Delegate.Combine(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
			SpawnPlayerPortal.A_PortalClosed = (Action)Delegate.Combine(SpawnPlayerPortal.A_PortalClosed, new Action(OnPortalClosed));
			GameManager.A_GameOver = (Action)Delegate.Combine(GameManager.A_GameOver, new Action(OnGameOver));
		}

		private void OnDestroy()
		{
			PlayerXp.A_LevelUp = (Action<int>)Delegate.Remove(PlayerXp.A_LevelUp, new Action<int>(OnLevelUp));
			MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventoryInitialized));
			SpawnPlayerPortal.A_PortalClosed = (Action)Delegate.Remove(SpawnPlayerPortal.A_PortalClosed, new Action(OnPortalClosed));
			GameManager.A_GameOver = (Action)Delegate.Remove(GameManager.A_GameOver, new Action(OnGameOver));
		}

		private void OnGameOver()
		{
			rewardQueue.Clear();
			nextMapQueue.Clear();
		}

		private void OnPortalClosed()
		{
			if (!MapController.IsFirstStage())
			{
				foreach (EEncounter item in nextMapQueue)
				{
					AddEncounter(item);
				}
			}
			nextMapQueue = new List<EEncounter>();
		}

		private bool QueueEncountersForNextMap()
		{
			return MyPlayer.Instance.isTeleporting;
		}

		public bool HasEncounter()
		{
			if (!encounterInProgress)
			{
				return closedEncounterThisFrame;
			}
			return true;
		}

		public void AddEncounter(EEncounter rewardWindowType)
		{
			if (QueueEncountersForNextMap())
			{
				nextMapQueue.Add(rewardWindowType);
				return;
			}
			rewardQueue.Enqueue(rewardWindowType);
			if (!encounterInProgress)
			{
				PopReward();
			}
		}

		public void RewardFinished()
		{
			activeEncounterWindow.OnClose();
			activeEncounterWindow = null;
			encounterInProgress = false;
			closedEncounterThisFrame = true;
			if (rewardQueue.Count > 0)
			{
				while (rewardQueue.Count > 1 && rewardQueue.Peek() == EEncounter.Levelup && IsPlayerMaxed())
				{
					rewardQueue.Dequeue();
				}
				PopReward();
			}
			else
			{
				MyTime.Unpause();
				A_WindowClosed?.Invoke();
			}
		}

		private void PopReward()
		{
			if (MyPlayer.Instance == null || MyPlayer.Instance.IsDead())
			{
				return;
			}
			encounterInProgress = true;
			EEncounter eEncounter = rewardQueue.Dequeue();
			switch (eEncounter)
			{
			case EEncounter.ChestNormal:
			case EEncounter.ChestFree:
			case EEncounter.ChestEvil:
			case EEncounter.ChestFreeCrypt:
			case EEncounter.ChestGhost:
				activeEncounterWindow = chestWindow;
				break;
			case EEncounter.Levelup:
			case EEncounter.Moai:
			case EEncounter.ShadyGuy:
				activeEncounterWindow = levelupScreen;
				break;
			case EEncounter.Microwave:
				activeEncounterWindow = microwaveWindow;
				break;
			default:
				activeEncounterWindow = genericEncounterWindow;
				break;
			}
			MyTime.Pause();
			activeEncounterWindow?.Open(eEncounter);
			A_WindowOpened?.Invoke();
		}

		private void OnInventoryInitialized(PlayerInventory inventory)
		{
			currentLevel = inventory.playerXp.level;
		}

		private void LateUpdate()
		{
			closedEncounterThisFrame = false;
		}

		private void Start()
		{
			if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
			{
				currentLevel = MyPlayer.Instance.inventory.playerXp.level;
			}
		}

		private void OnLevelUp(int level)
		{
			if (!IsPlayerMaxed())
			{
				int num = level - currentLevel;
				bool flag = SaveManager.Instance.config.cfGameSettings.auto_select_upgrades == 1 && (float)currentLevel >= SaveManager.Instance.config.cfGameSettings.auto_select_after_level;
				for (int i = 0; i < num; i++)
				{
					if (flag && activeEncounterWindow != levelupScreen)
					{
						if (IsPlayerMaxed())
						{
							break;
						}
						UpgradePicker.AutoSelectUpgrade();
					}
					else
					{
						AddEncounter(EEncounter.Levelup);
					}
				}
			}
			currentLevel = level;
		}

		private bool IsPlayerMaxed()
		{
			if (MyPlayer.Instance.inventory.weaponInventory.IsMaxed())
			{
				return MyPlayer.Instance.inventory.tomeInventory.IsMaxed();
			}
			return false;
		}

		public EncounterWindows()
		{
			rewardQueue = new Queue<EEncounter>();
		}

		static EncounterWindows()
		{
			nextMapQueue = new List<EEncounter>();
		}
	}
}

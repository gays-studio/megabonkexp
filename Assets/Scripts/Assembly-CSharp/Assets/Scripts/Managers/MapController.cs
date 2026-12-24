using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Other;
using UnityEngine.SceneManagement;

namespace Assets.Scripts.Managers
{
	public class MapController
	{
		private static PlayerInventory inventory;

		public static int index = 0;

		private static bool isFinalBossStage = false;

		private const string finalBossMapName = "FinalBossMap";

		private static bool reseting = false;

		public static Action A_NewRunStarted;

		public static RunConfig runConfig;

		private static string mainMenuSceneName = "MainMenu";

		public static MapData currentMap { get; private set; }

		public static StageData currentStage { get; private set; }

		public static void RestartRun()
		{
			reseting = true;
			StartNewMap(runConfig);
		}

		public static void StartNewMap(RunConfig newRunConfig)
		{
			TryCleanupInventory();
			inventory = null;
			runConfig = newRunConfig;
			currentMap = runConfig.mapData;
			index = -1;
			isFinalBossStage = false;
			LoadNextStage();
			A_NewRunStarted?.Invoke();
		}

		private static void TryCleanupInventory()
		{
			if (inventory != null)
			{
				inventory.Cleanup();
			}
		}

		public static void LoadNextStage()
		{
			if (!reseting && MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
			{
				inventory = GameManager.Instance.GetPlayerInventory();
			}
			reseting = false;
			index++;
			currentStage = currentMap.stages[index];
			TransitionUI.Instance.StartLoadingMap("LoadingScreen");
		}

		public static void LoadFinalStage()
		{
			if (!reseting && MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
			{
				inventory = GameManager.Instance.GetPlayerInventory();
			}
			isFinalBossStage = true;
			reseting = false;
			TransitionUI.Instance.StartLoadingMap("LoadingScreen");
		}

		public static bool IsFirstStage()
		{
			return index == 0;
		}

		public static int GetStageIndex()
		{
			return index;
		}

		public static bool IsLastStage()
		{
			return index == currentMap.stages.Length - 1;
		}

		public static bool IsFinalBossStage()
		{
			return isFinalBossStage;
		}

		public static void TestFinalBoss()
		{
			isFinalBossStage = true;
			index = 2;
		}

		public static bool IsTierFinalStage()
		{
			return index == runConfig.mapTierIndex;
		}

		public static PlayerInventory GetPlayerInventory(CharacterData data)
		{
			if (inventory == null)
			{
				inventory = new PlayerInventory(data);
			}
			return inventory;
		}

		public static bool HasPlayerInventory()
		{
			return inventory != null;
		}

		public static void TestMap(MapData mapData, StageData stageData)
		{
			currentMap = mapData;
			currentStage = stageData;
			for (int i = 0; i < mapData.stages.Length; i++)
			{
				if (mapData.stages[i] == stageData)
				{
					index = i;
				}
			}
			runConfig = new RunConfig
			{
				mapData = mapData,
				stageData = stageData,
				mapTierIndex = 2
			};
		}

		public static void TestMap(RunConfig testConfig)
		{
			CharacterData characterData = DataManager.Instance.GetCharacterData(CharacterMenu.selectedCharacter);
			inventory = new PlayerInventory(characterData);
			index = 2;
			isFinalBossStage = true;
			runConfig = testConfig;
			currentMap = runConfig.mapData;
			currentStage = runConfig.stageData;
		}

		public static bool IsMainMenu()
		{
			return SceneManager.GetActiveScene().name == mainMenuSceneName;
		}
	}
}

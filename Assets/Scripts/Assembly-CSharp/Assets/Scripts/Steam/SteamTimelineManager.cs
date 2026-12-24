using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Managers;
using Steamworks;

namespace Assets.Scripts.Steam
{
	public static class SteamTimelineManager
	{
		public static void Init()
		{
			GameManager.A_StageStarted += OnStageStarted;
			PlayerHealth.A_Died += OnPlayerDied;
			InteractableBossSpawner.A_BossSpawned += OnBossSpawned;
			SummonerController.A_MiniBoss += OnMiniBoss;
			SummonerController.A_SwarmStarted += OnSwarmStarted;
			SummonerController.A_FinalSwarmStarted += OnFinalSwarmStarted;
			MainMenu.A_MenuOpened += OnMainMenu;
			OnMainMenu();
		}

		public static void OnDestroy()
		{
			GameManager.A_StageStarted -= OnStageStarted;
			PlayerHealth.A_Died -= OnPlayerDied;
			InteractableBossSpawner.A_BossSpawned -= OnBossSpawned;
			SummonerController.A_MiniBoss -= OnMiniBoss;
			SummonerController.A_SwarmStarted -= OnSwarmStarted;
			SummonerController.A_FinalSwarmStarted -= OnFinalSwarmStarted;
			MainMenu.A_MenuOpened -= OnMainMenu;
		}

		private static void OnStageStarted()
		{
			if (MapController.IsFirstStage())
			{
				SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Playing);
				SteamTimeline.AddTimelineEvent("steam_bolt", "Run Started", "A new run has been started (" + MapController.currentMap.GetName() + ")", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
			}
			else
			{
				SteamTimeline.AddTimelineEvent("steam_flag", $"Next Stage ({MapController.GetStageIndex() + 1})", $"Teleported to next stage (Stage {MapController.GetStageIndex() + 1})", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
			}
		}

		private static void OnPlayerDied()
		{
			SteamTimeline.AddTimelineEvent("steam_death", "Run Ended", "The run is over", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
		}

		public static void OnMainMenu()
		{
			SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Menus);
		}

		private static void OnBossSpawned()
		{
			SteamTimeline.AddTimelineEvent("steam_attack", "Boss", "A boss has appeared", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
		}

		private static void OnMiniBoss()
		{
			SteamTimeline.AddTimelineEvent("steam_attack", "Mini Boss", "A miniboss has appeared", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
		}

		private static void OnSwarmStarted()
		{
			SteamTimeline.AddTimelineEvent("steam_caution", "Swarm", "A swarm has started", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
		}

		private static void OnFinalSwarmStarted()
		{
			SteamTimeline.AddTimelineEvent("steam_caution", "Final Swarm", "The final swarm has started", 0u, 0f, 0f, ETimelineEventClipPriority.k_ETimelineEventClipPriority_Standard);
		}
	}
}

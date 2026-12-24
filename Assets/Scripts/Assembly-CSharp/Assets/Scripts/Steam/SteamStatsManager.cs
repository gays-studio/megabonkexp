using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;

namespace Assets.Scripts.Steam
{
	public static class SteamStatsManager
	{
		public static bool areStatsReady;

		private static Callback<UserStatsReceived_t> m_UserStatsReceived;

		private static bool hasQueuedUpload;

		private static float uploadReadyAtTime;

		private static float uploadCooldown;

		private static Dictionary<string, int> cachedStatUpdates;

		private static float setCachedStatsInterval;

		private static float nextSetCachedStatsTime;

		private static bool hasChanges;

		public static void Init()
		{
			if (SteamManager.IsInitialized())
			{
				RequestStats();
			}
			SteamManager.A_UpdateComponents += Update;
			SteamManager.A_Initialized += RequestStats;
			GameManager.A_GameOver += QueueUpload;
			MainMenu.A_MenuOpened += QueueUpload;
			MyStats.A_StatUpdated += OnStatUpdated;
			m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
		}

		public static void OnDestroy()
		{
			SteamManager.A_UpdateComponents -= Update;
			SteamManager.A_Initialized -= RequestStats;
			GameManager.A_GameOver -= QueueUpload;
			MainMenu.A_MenuOpened -= QueueUpload;
			MyStats.A_StatUpdated -= OnStatUpdated;
		}

		public static void RequestStats()
		{
			SteamUserStats.RequestCurrentStats();
		}

		private static void QueueUpload()
		{
			if (hasChanges)
			{
				hasQueuedUpload = true;
			}
		}

		private static void Update()
		{
			if (Time.time > nextSetCachedStatsTime)
			{
				SetCachedStats();
				nextSetCachedStatsTime = Time.time + setCachedStatsInterval;
			}
			if (hasQueuedUpload && Time.time > uploadReadyAtTime)
			{
				TryUploadStats();
			}
		}

		private static void TryUploadStats()
		{
			if (!hasChanges || Time.time < uploadReadyAtTime || (GameManager.Instance != null && !MyTime.paused))
			{
				return;
			}
			uploadReadyAtTime = Time.time + uploadCooldown;
			if (!areStatsReady)
			{
				RequestStats();
				return;
			}
			hasChanges = false;
			hasQueuedUpload = false;
			SteamUserStats.StoreStats();
		}

		private static void OnStatUpdated(string arg1, MyStat arg2)
		{
			if (arg2 != null)
			{
				cachedStatUpdates[arg1] = Mathf.RoundToInt(arg2.value);
			}
		}

		private static void SetCachedStats()
		{
			if (!areStatsReady || cachedStatUpdates.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<string, int> cachedStatUpdate in cachedStatUpdates)
			{
				SteamUserStats.SetStat(cachedStatUpdate.Key, cachedStatUpdate.Value);
			}
			cachedStatUpdates.Clear();
			hasChanges = true;
		}

		private static void OnUserStatsReceived(UserStatsReceived_t param)
		{
			if (param.m_steamIDUser.m_SteamID != SteamManager.steamId)
			{
				MyLogger.LogError("Got steam stats for another user");
			}
			else if (param.m_nGameID != SteamManager.APP_ID.m_AppId)
			{
				MyLogger.LogError("Got steam stats from another app");
			}
			else if (param.m_eResult == EResult.k_EResultOK)
			{
				areStatsReady = true;
				SteamAchievementsManager.CheckAchievements();
			}
			else
			{
				MyLogger.LogError("Failed to get steam stats: " + param.m_eResult);
			}
		}

		static SteamStatsManager()
		{
			areStatsReady = false;
			uploadCooldown = 60f;
			cachedStatUpdates = new Dictionary<string, int>();
			setCachedStatsInterval = 1f;
			hasChanges = false;
		}
	}
}

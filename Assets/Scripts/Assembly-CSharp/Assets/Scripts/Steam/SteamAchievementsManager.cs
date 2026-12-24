using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;

namespace Assets.Scripts.Steam
{
	public static class SteamAchievementsManager
	{
		public static bool ENABLED = true;

		private static bool hasQueuedUpload;

		private static float uploadAtTime;

		public static void Init()
		{
			MyAchievements.A_TryUnlock += TryUnlockAchievement;
			SteamManager.A_UpdateComponents += Update;
		}

		public static void OnDestroy()
		{
			MyAchievements.A_TryUnlock -= TryUnlockAchievement;
			SteamManager.A_UpdateComponents -= Update;
		}

		private static void Update()
		{
			if (ENABLED && hasQueuedUpload && Time.time > uploadAtTime)
			{
				hasQueuedUpload = false;
				TryUploadAchievements();
			}
		}

		public static void TryUnlockAchievement(string achievementKey)
		{
			if (!ENABLED)
			{
				return;
			}
			if (!SteamUserStats.GetAchievement(achievementKey, out var pbAchieved))
			{
				MyLogger.LogError("Bad result for achievement unlock for Steam...");
			}
			else if (!pbAchieved && SteamUserStats.SetAchievement(achievementKey))
			{
				QueueUpload();
			}
		}

		private static void QueueUpload()
		{
			uploadAtTime = Time.time + 5f;
			hasQueuedUpload = true;
		}

		private static void TryUploadAchievements()
		{
			SteamUserStats.StoreStats();
		}

		public static void CheckAchievements()
		{
			foreach (MyAchievement unsortedAchievement in DataManager.Instance.unsortedAchievements)
			{
				if (MyAchievements.IsUnlocked(unsortedAchievement))
				{
					TryUnlockAchievement(unsortedAchievement.internalName);
				}
			}
		}
	}
}

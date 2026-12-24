using System;
using Actors.Enemies;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	public static class LogUtility
	{
		public static int numMaxChallenges = 6;

		public static int GetNumMaxEntries()
		{
			return Enum.GetValues(typeof(EEnemy)).Length;
		}

		public static int GetNumUnlockedEntries()
		{
			int num = 0;
			foreach (EEnemy value in Enum.GetValues(typeof(EEnemy)))
			{
				if (IsEntryUnlocked(value))
				{
					num++;
				}
			}
			return num;
		}

		public static bool IsEntryUnlocked(EEnemy enemy)
		{
			return SaveManager.Instance.stats.enemyLogs[enemy].kills > 0;
		}

		public static void GetChallengeProgress(EEnemy eEnemy, out float currentChallengeProgress, out int numChallengesClaimed, out int numKills, out int numKillsForNextChallengeTier)
		{
			EnemyLog enemyLog = SaveManager.Instance.stats.enemyLogs[eEnemy];
			numKills = enemyLog.kills;
			numKillsForNextChallengeTier = GetNumChallengeKills(eEnemy, enemyLog.currentChallengeTier);
			numChallengesClaimed = enemyLog.currentChallengeTier;
			currentChallengeProgress = Mathf.Clamp01((float)numKills / (float)numKillsForNextChallengeTier);
		}

		public static bool HasUnclaimedReward(EEnemy eEnemy)
		{
			GetChallengeProgress(eEnemy, out var currentChallengeProgress, out var numChallengesClaimed, out var _, out var _);
			if (currentChallengeProgress >= 1f)
			{
				return numChallengesClaimed < numMaxChallenges;
			}
			return false;
		}

		public static bool HasAnyUnclaimedReward()
		{
			foreach (EEnemy value in Enum.GetValues(typeof(EEnemy)))
			{
				if (HasUnclaimedReward(value))
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasClaimedAllRewards(EEnemy eEnemy)
		{
			return SaveManager.Instance.stats.enemyLogs[eEnemy].currentChallengeTier >= numMaxChallenges;
		}

		public static int GetNumChallengeKills(EEnemy eEnemy, int tier)
		{
			int num = ((tier > 0) ? ((int)Mathf.Pow(10f, tier + 1)) : 1);
			EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
			if (enemyData == null)
			{
				return 0;
			}
			float num2 = 1f / enemyData.creditCost;
			return Mathf.CeilToInt((float)num * num2);
		}

		public static int GetReward(EEnemy eEnemy)
		{
			return (SaveManager.Instance.stats.enemyLogs[eEnemy].currentChallengeTier + 1) * 100;
		}
	}
}

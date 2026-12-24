using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.MapsAndStages;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	[Serializable]
	public class MenuMeta
	{
		public EMap lastSelectedMap;

		public Dictionary<EMap, MapProgress> mapsProgress;

		private int numRunsForUnlocks;

		private int numRunsForLeaderboards;

		private int numRunsForQuests;

		private int numRunsForQuickQuests;

		private int numRunsForShop;

		public bool hasVisitedUnlocks;

		public bool hasVisitedQuests;

		public bool hasVisitedShop;

		public bool HasMenuUnlocks()
		{
			return MyStats.GetStat(EMyStat.runs.ToString()) >= (float)numRunsForUnlocks;
		}

		public bool HasMenuQuests()
		{
			return MyStats.GetStat(EMyStat.runs.ToString()) >= (float)numRunsForQuests;
		}

		public bool HasMenuShop()
		{
			return MyStats.GetStat(EMyStat.runs.ToString()) >= (float)numRunsForShop;
		}

		public bool HasQuickQuests()
		{
			return MyStats.GetStat(EMyStat.runs.ToString()) >= (float)numRunsForQuickQuests;
		}

		public bool HasLeaderboards()
		{
			if (SaveManager.Instance.config.cfGameSettings.hide_leaderboards == 1)
			{
				return false;
			}
			return MyStats.GetStat(EMyStat.runs.ToString()) >= (float)numRunsForLeaderboards;
		}

		public MapProgress GetMapProgress(EMap map)
		{
			VerifyMap(map);
			return mapsProgress[map];
		}

		private void VerifyMap(EMap map)
		{
			if (!mapsProgress.ContainsKey(map))
			{
				mapsProgress.Add(map, new MapProgress());
			}
		}

		public void SetTier(EMap map, int tier)
		{
			VerifyMap(map);
			mapsProgress[map].lastSelectTier = tier;
		}

		public void SetTierCompletion(EMap map, int tier)
		{
			VerifyMap(map);
			if (!mapsProgress[map].completedTiers.Contains(tier))
			{
				mapsProgress[map].CompleteTier(tier);
			}
		}

		public int GetLastSelectedTier(EMap map)
		{
			VerifyMap(map);
			return mapsProgress[map].lastSelectTier;
		}

		public bool IsTierCompleted(EMap map, int tier)
		{
			VerifyMap(map);
			return mapsProgress[map].completedTiers.Contains(tier);
		}

		public int GetHighestCompletedTier(EMap map)
		{
			VerifyMap(map);
			int num = -1;
			foreach (int completedTier in mapsProgress[map].completedTiers)
			{
				if (completedTier >= num)
				{
					num = completedTier;
				}
			}
			return num;
		}

		public MenuMeta()
		{
			lastSelectedMap = EMap.Forest;
			mapsProgress = new Dictionary<EMap, MapProgress>();
			numRunsForUnlocks = 1;
			numRunsForLeaderboards = 2;
			numRunsForQuests = 4;
			numRunsForQuickQuests = 5;
			numRunsForShop = 6;
		}
	}
}

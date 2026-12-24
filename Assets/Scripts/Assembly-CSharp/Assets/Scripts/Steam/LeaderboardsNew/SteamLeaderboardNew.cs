using System;
using System.Collections.Generic;
using Assets.Scripts.Utility;
using Steamworks;

namespace Assets.Scripts.Steam.LeaderboardsNew
{
	public class SteamLeaderboardNew
	{
		public string lbName;

		public string lbNameFriends;

		public SteamLeaderboard_t lbHandle;

		public SteamLeaderboard_t lbHandleFriends;

		public List<LeaderboardEntry> globalEntries = new List<LeaderboardEntry>();

		public List<LeaderboardEntry> friendsEntries = new List<LeaderboardEntry>();

		public LeaderboardEntry localEntry;

		public int localEntryRankFriends;

		public static Action<SteamLeaderboardNew> A_LeaderboardReady;

		private bool isSingleBoard;

		public bool scanForLegit;

		private int leaderboardEntriesPerRequest;

		private int currentIndex;

		private int numEntriesGlobal;

		private int numEntriesFriends;

		private int numDesiredGlobalEntries;

		private bool hasFriends;

		private bool hasGlobal;

		public SteamLeaderboardNew(string name, bool singleBoard = false, int entriesPerRequest = 200, int desiredNumEntries = 150, bool scanForLegit = true)
		{
			isSingleBoard = singleBoard;
			leaderboardEntriesPerRequest = entriesPerRequest;
			numDesiredGlobalEntries = desiredNumEntries;
			this.scanForLegit = scanForLegit;
			if (singleBoard)
			{
				lbName = name;
				return;
			}
			lbName = "v2_" + name;
			lbNameFriends = "v2_" + name + "_friends";
		}

		public void SetHandle(SteamLeaderboard_t handle, string lb)
		{
			if (IsFriendsLb(lb))
			{
				lbHandleFriends = handle;
			}
			else
			{
				lbHandle = handle;
			}
		}

		private bool IsFriendsLb(string lb)
		{
			return lb.Contains("friends");
		}

		public bool IsReadyToDownloadEntries()
		{
			if (isSingleBoard)
			{
				return lbHandle.m_SteamLeaderboard != 0;
			}
			if (lbHandle.m_SteamLeaderboard != 0L)
			{
				return lbHandleFriends.m_SteamLeaderboard != 0;
			}
			return false;
		}

		public bool IsReadyToDisplay()
		{
			if (hasGlobal)
			{
				return hasFriends;
			}
			return false;
		}

		public int GetTotalEntries(string lb)
		{
			if (IsFriendsLb(lb))
			{
				return numEntriesFriends;
			}
			return numEntriesGlobal;
		}

		public void Refresh()
		{
			friendsEntries = new List<LeaderboardEntry>();
			globalEntries = new List<LeaderboardEntry>();
			currentIndex = 0;
			hasFriends = false;
			hasGlobal = false;
			localEntry = null;
			localEntryRankFriends = 0;
			numEntriesGlobal = 0;
			numEntriesFriends = 0;
			RequestGlobalEntries();
			if (!isSingleBoard)
			{
				SteamLeaderboardsManagerNew.DownloadLeaderboardEntries(lbNameFriends, lbHandleFriends, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 0, 500);
			}
		}

		private void RequestGlobalEntries()
		{
			SteamLeaderboardsManagerNew.DownloadLeaderboardEntries(lbName, lbHandle, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, currentIndex, currentIndex + leaderboardEntriesPerRequest);
			currentIndex += leaderboardEntriesPerRequest + 1;
		}

		public void OnDownloadResults(string lbNameDownloaded, LeaderboardScoresDownloaded_t param)
		{
			if (lbNameDownloaded == lbName)
			{
				OnDownloadResultsGlobal(param);
			}
			else if (lbNameDownloaded == lbNameFriends)
			{
				OnDownloadResultsFriends(param);
			}
			else
			{
				MyLogger.LogError("OnDownloadResults called with unknown lbName: " + lbNameDownloaded);
			}
		}

		private void OnDownloadResultsGlobal(LeaderboardScoresDownloaded_t param)
		{
			numEntriesGlobal = SteamUserStats.GetLeaderboardEntryCount(lbHandle);
			MyLogger.Log($"[{lbName}] OnDownloadResults, total entries: {numEntriesGlobal}");
			for (int i = 0; i < param.m_cEntryCount; i++)
			{
				int[] array = new int[Leaderboards.numMaxDeatils];
				SteamUserStats.GetDownloadedLeaderboardEntry(param.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, array, array.Length);
				if (!scanForLegit || Leaderboards.CanShowScore(pLeaderboardEntry.m_steamIDUser.m_SteamID, pLeaderboardEntry.m_nScore, array, out var _))
				{
					globalEntries.Add(new LeaderboardEntry(pLeaderboardEntry, array));
				}
			}
			if (param.m_cEntryCount >= leaderboardEntriesPerRequest && globalEntries.Count < numDesiredGlobalEntries)
			{
				RequestGlobalEntries();
				return;
			}
			MyLogger.Log("[" + lbName + "] No more entries to request");
			hasGlobal = true;
			CheckIfLeaderboardsAreReady();
		}

		private void OnDownloadResultsFriends(LeaderboardScoresDownloaded_t param)
		{
			MyLogger.Log("Processing friends entries");
			numEntriesFriends = SteamUserStats.GetLeaderboardEntryCount(lbHandleFriends);
			for (int i = 0; i < param.m_cEntryCount; i++)
			{
				int[] array = new int[Leaderboards.numMaxDeatils];
				SteamUserStats.GetDownloadedLeaderboardEntry(param.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, array, array.Length);
				if (pLeaderboardEntry.m_steamIDUser.m_SteamID == SteamManager.steamId)
				{
					localEntry = new LeaderboardEntry(pLeaderboardEntry, array);
					localEntryRankFriends = i + 1;
					friendsEntries.Add(localEntry);
				}
				else
				{
					friendsEntries.Add(new LeaderboardEntry(pLeaderboardEntry, array));
				}
			}
			hasFriends = true;
			CheckIfLeaderboardsAreReady();
		}

		private void CheckIfLeaderboardsAreReady()
		{
			if ((isSingleBoard && hasGlobal) || (hasFriends && hasGlobal))
			{
				A_LeaderboardReady?.Invoke(this);
			}
		}

		public void OnDownloadResultsLocal(string lbNameDownloaded, LeaderboardScoresDownloaded_t param)
		{
			for (int i = 0; i < param.m_cEntryCount; i++)
			{
				int[] array = new int[Leaderboards.numMaxDeatils];
				SteamUserStats.GetDownloadedLeaderboardEntry(param.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, array, array.Length);
				localEntry = new LeaderboardEntry(pLeaderboardEntry, array);
			}
		}
	}
}

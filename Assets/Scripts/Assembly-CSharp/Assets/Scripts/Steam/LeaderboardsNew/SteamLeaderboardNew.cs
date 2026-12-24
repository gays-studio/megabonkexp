using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Steamworks;

namespace Assets.Scripts.Steam.LeaderboardsNew
{
	public class SteamLeaderboardNew
	{
		public string lbName;

		public string lbNameFriends;

		public SteamLeaderboard_t lbHandle;

		public SteamLeaderboard_t lbHandleFriends;

		public List<LeaderboardEntry> globalEntries;

		public List<LeaderboardEntry> friendsEntries;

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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2225240) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void SetHandle(SteamLeaderboard_t handle, string lb)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222536E) is corrupt (Mismatched instance parameter. Expecting an instance of System.String, actually {'this' (function parameter, type Assets.Scripts.Steam.LeaderboardsNew.SteamLeaderboardNew)}) and cannot be created as IL.");
		}

		private bool IsFriendsLb(string lb)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22253B3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsReadyToDownloadEntries()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22253D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public bool IsReadyToDisplay()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2225404) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetTotalEntries(string lb)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2225449) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Refresh()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22254CC) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void RequestGlobalEntries()
		{
			throw new AnalysisFailedException("An action of type AddRegToRegAction at (0x222565E) is corrupt (Missing an argument) and cannot be created as IL.");
		}

		public void OnDownloadResults(string lbNameDownloaded, LeaderboardScoresDownloaded_t param)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22256BF) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		private void OnDownloadResultsGlobal(LeaderboardScoresDownloaded_t param)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22257B7) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void OnDownloadResultsFriends(LeaderboardScoresDownloaded_t param)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2225B6A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private void CheckIfLeaderboardsAreReady()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2225EF4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void OnDownloadResultsLocal(string lbNameDownloaded, LeaderboardScoresDownloaded_t param)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2225FA0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

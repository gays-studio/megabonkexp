using System;
using System.Collections.Generic;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Assets.Scripts.Utility;
using Steamworks;

public static class SteamLeaderboardsManagerNew
{
	public const string lbVersion = "v2";

	public const string killsLb = "kills";

	public const string killsLbWeekly = "kills_weekly";

	public const string friendsLb = "friends";

	public static SteamLeaderboardNew leaderboardKillsAllTime;

	public static SteamLeaderboardNew leaderboardKillsWeekly;

	public static SteamLeaderboardNew leaderboardBannedPlayers;

	private static List<SteamLeaderboardNew> leaderboardNames;

	private static Dictionary<string, SteamLeaderboardNew> lbNameToLeaderboard;

	public static HashSet<ulong> cheaters;

	private static Dictionary<string, CallResult<LeaderboardFindResult_t>> leaderboardFindResults;

	private static Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> leaderboardScoresDownloadedResults;

	private static Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>> leaderboardScoresDownloadedLocalResults;

	private static Dictionary<string, CallResult<LeaderboardScoreUploaded_t>> leaderboardScoreUploadResults;

	public static Action A_CheatersUpdated;

	private static bool initialized;

	private static Queue<LeaderboardUploadQueued> uploadQueue;

	private static bool isLeaderboardUploadInProgress;

	private static DateTime currentUploadStartTime;

	private static float uploadTimeoutSeconds;

	public static Action<string, int> A_LeaderboardScoreUploaded;

	public static void Init()
	{
		initialized = true;
		lbNameToLeaderboard[leaderboardBannedPlayers.lbName] = leaderboardBannedPlayers;
		FindLeaderboard(leaderboardBannedPlayers.lbName);
		foreach (SteamLeaderboardNew leaderboardName in leaderboardNames)
		{
			lbNameToLeaderboard[leaderboardName.lbName] = leaderboardName;
			lbNameToLeaderboard[leaderboardName.lbNameFriends] = leaderboardName;
			FindLeaderboard(leaderboardName.lbName);
			FindLeaderboard(leaderboardName.lbNameFriends);
		}
		SteamLeaderboardNew.A_LeaderboardReady += OnLeaderboardReady;
		SteamManager.A_UpdateComponents += Update;
	}

	public static void OnDestroy()
	{
		foreach (CallResult<LeaderboardFindResult_t> value in leaderboardFindResults.Values)
		{
			value?.Dispose();
		}
		foreach (CallResult<LeaderboardScoresDownloaded_t> value2 in leaderboardScoresDownloadedResults.Values)
		{
			value2?.Dispose();
		}
		foreach (CallResult<LeaderboardScoresDownloaded_t> value3 in leaderboardScoresDownloadedLocalResults.Values)
		{
			value3?.Dispose();
		}
		foreach (CallResult<LeaderboardScoreUploaded_t> value4 in leaderboardScoreUploadResults.Values)
		{
			value4?.Dispose();
		}
		SteamLeaderboardNew.A_LeaderboardReady -= OnLeaderboardReady;
		SteamManager.A_UpdateComponents -= Update;
	}

	private static void Update()
	{
		CheckUploadQueue();
	}

	public static void MenuOpened()
	{
		TryRefreshLeaderboard(leaderboardKillsWeekly.lbName);
		TryRefreshLeaderboard(leaderboardKillsAllTime.lbName);
		TryRefreshLeaderboard(leaderboardBannedPlayers.lbName);
	}

	public static void QueueLeaderboardUpload(string leaderboardName, int score, int[] details, bool isFriendsLb)
	{
		uploadQueue.Enqueue(new LeaderboardUploadQueued(leaderboardName, score, details, isFriendsLb));
	}

	private static void CheckUploadQueue()
	{
		if (isLeaderboardUploadInProgress)
		{
			if ((DateTime.UtcNow - currentUploadStartTime).TotalSeconds > (double)uploadTimeoutSeconds)
			{
				MyLogger.LogError("Leaderboard upload timed out — skipping");
				isLeaderboardUploadInProgress = false;
			}
		}
		else if (uploadQueue.Count > 0)
		{
			LeaderboardUploadQueued leaderboardUploadQueued = uploadQueue.Dequeue();
			isLeaderboardUploadInProgress = true;
			currentUploadStartTime = DateTime.UtcNow;
			UploadLeaderboardScore(leaderboardUploadQueued.name, leaderboardUploadQueued.score, leaderboardUploadQueued.details, leaderboardUploadQueued.isFriends);
		}
	}

	public static void FindLeaderboard(string leaderboardName)
	{
		SteamAPICall_t hAPICall = SteamUserStats.FindLeaderboard(leaderboardName);
		CallResult<LeaderboardFindResult_t> callResult = CallResult<LeaderboardFindResult_t>.Create(OnLeaderboardFindResult);
		callResult.Set(hAPICall, null);
		leaderboardFindResults[leaderboardName] = callResult;
	}

	public static void DownloadLeaderboardEntries(string lbName, SteamLeaderboard_t handle, ELeaderboardDataRequest dataRequest, int rangeStart, int rangeEnd)
	{
		if (!lbNameToLeaderboard.ContainsKey(lbName))
		{
			MyLogger.Log("Couldn't find lb: " + lbName);
			return;
		}
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(handle, dataRequest, rangeStart, rangeEnd);
		CallResult<LeaderboardScoresDownloaded_t> callResult = null;
		callResult = CallResult<LeaderboardScoresDownloaded_t>.Create(delegate(LeaderboardScoresDownloaded_t param, bool failure)
		{
			if (!failure && param.m_hSteamLeaderboard.m_SteamLeaderboard != 0)
			{
				string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
				if (lbNameToLeaderboard.ContainsKey(leaderboardName))
				{
					lbNameToLeaderboard[leaderboardName].OnDownloadResults(leaderboardName, param);
				}
			}
			callResult?.Dispose();
		});
		callResult.Set(hAPICall, null);
		MyLogger.Log($"Requested {lbName} entries from {rangeStart} to {rangeEnd}");
	}

	public static void DownloadLeaderboardEntryLocal(string lbName, SteamLeaderboard_t handle)
	{
		if (!lbNameToLeaderboard.ContainsKey(lbName))
		{
			MyLogger.Log("Couldn't find lb: " + lbName);
			return;
		}
		CSteamID[] array = new CSteamID[1] { SteamUser.GetSteamID() };
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(handle, array, array.Length);
		CallResult<LeaderboardScoresDownloaded_t> callResult = CallResult<LeaderboardScoresDownloaded_t>.Create(LeaderboardScoresDownloadedLocal);
		callResult.Set(hAPICall, null);
		leaderboardScoresDownloadedLocalResults[lbName] = callResult;
	}

	public static void UploadLeaderboardScore(string leaderboardName, int score, int[] details, bool isFriendsLb)
	{
		if (!initialized)
		{
			MyLogger.LogError("Leaderboards not initialized, can't upload");
			return;
		}
		if (!lbNameToLeaderboard.ContainsKey(leaderboardName))
		{
			MyLogger.Log("Can't upload score to leaderboard " + leaderboardName + " because it doesn't exist");
			isLeaderboardUploadInProgress = false;
			return;
		}
		SteamLeaderboardNew steamLeaderboardNew = lbNameToLeaderboard[leaderboardName];
		if (steamLeaderboardNew == null || !steamLeaderboardNew.IsReadyToDisplay())
		{
			MyLogger.LogError("Can't upload because leaderboard is not ready");
			isLeaderboardUploadInProgress = false;
			return;
		}
		if (steamLeaderboardNew.localEntry != null && (float)steamLeaderboardNew.localEntry.leaderboardEntry.m_nScore > (float)score)
		{
			MyLogger.Log("Score is not better than current score, not uploading");
			isLeaderboardUploadInProgress = false;
			return;
		}
		MyLogger.Log("Uploading leaderboard score to: " + leaderboardName);
		SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(isFriendsLb ? steamLeaderboardNew.lbHandleFriends : steamLeaderboardNew.lbHandle, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, score, details, details.Length);
		CallResult<LeaderboardScoreUploaded_t> callResult = CallResult<LeaderboardScoreUploaded_t>.Create(LeaderboardScoreUploaded);
		callResult.Set(hAPICall, null);
		leaderboardScoreUploadResults[leaderboardName] = callResult;
	}

	private static void TryRefreshLeaderboard(string lbName)
	{
		if (initialized && lbNameToLeaderboard[lbName].IsReadyToDownloadEntries())
		{
			lbNameToLeaderboard[lbName].Refresh();
		}
	}

	public static SteamLeaderboardNew GetLeaderboard(string lbName)
	{
		if (!lbNameToLeaderboard.ContainsKey(lbName))
		{
			return null;
		}
		return lbNameToLeaderboard[lbName];
	}

	public static bool IsCheater(ulong steamid)
	{
		return cheaters.Contains(steamid);
	}

	private static void OnLeaderboardReady(SteamLeaderboardNew leaderboard)
	{
		if (leaderboard != leaderboardBannedPlayers)
		{
			return;
		}
		foreach (LeaderboardEntry globalEntry in leaderboardBannedPlayers.globalEntries)
		{
			cheaters.Add(globalEntry.leaderboardEntry.m_steamIDUser.m_SteamID);
		}
		A_CheatersUpdated?.Invoke();
	}

	private static void OnLeaderboardFindResult(LeaderboardFindResult_t param, bool bioFailure)
	{
		if (param.m_bLeaderboardFound == 0 || bioFailure)
		{
			MyLogger.Log("Error when finding leaderboard");
			return;
		}
		string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
		if (!lbNameToLeaderboard.ContainsKey(leaderboardName))
		{
			MyLogger.Log("Found unknown leaderboard: " + leaderboardName);
			return;
		}
		lbNameToLeaderboard[leaderboardName].SetHandle(param.m_hSteamLeaderboard, leaderboardName);
		leaderboardFindResults[leaderboardName].Dispose();
		leaderboardFindResults[leaderboardName] = null;
		TryRefreshLeaderboard(leaderboardName);
	}

	private static void LeaderboardScoresDownloadedLocal(LeaderboardScoresDownloaded_t param, bool biofailure)
	{
		if (biofailure || param.m_hSteamLeaderboard.m_SteamLeaderboard == 0)
		{
			MyLogger.Log("Error when receiving LOCAL leaderboard scores\nbiofailure: " + biofailure + "\nm_hSteamLeaderboard: " + param.m_hSteamLeaderboard.m_SteamLeaderboard + "\n");
			return;
		}
		string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
		if (!lbNameToLeaderboard.ContainsKey(leaderboardName))
		{
			MyLogger.Log("Couldn't find lb: " + leaderboardName);
			return;
		}
		lbNameToLeaderboard[leaderboardName].OnDownloadResultsLocal(leaderboardName, param);
		leaderboardScoresDownloadedLocalResults[leaderboardName].Dispose();
		leaderboardScoresDownloadedLocalResults[leaderboardName] = null;
	}

	private static void LeaderboardScoreUploaded(LeaderboardScoreUploaded_t param, bool biofailure)
	{
		isLeaderboardUploadInProgress = false;
		if (biofailure)
		{
			MyLogger.Log("Error when uploading to leaderboard");
			return;
		}
		string leaderboardName = SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard);
		if (param.m_bSuccess == 1 && param.m_bScoreChanged == 1)
		{
			A_LeaderboardScoreUploaded?.Invoke(leaderboardName, param.m_nGlobalRankNew);
		}
		leaderboardScoreUploadResults[SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard)].Dispose();
		leaderboardScoreUploadResults[SteamUserStats.GetLeaderboardName(param.m_hSteamLeaderboard)] = null;
	}

	static SteamLeaderboardsManagerNew()
	{
		leaderboardKillsAllTime = new SteamLeaderboardNew("kills");
		leaderboardKillsWeekly = new SteamLeaderboardNew("kills_weekly");
		leaderboardBannedPlayers = new SteamLeaderboardNew("banned_players", singleBoard: true, 1000, 1000, scanForLegit: false);
		leaderboardNames = new List<SteamLeaderboardNew> { leaderboardKillsAllTime, leaderboardKillsWeekly };
		lbNameToLeaderboard = new Dictionary<string, SteamLeaderboardNew>();
		cheaters = new HashSet<ulong>();
		leaderboardFindResults = new Dictionary<string, CallResult<LeaderboardFindResult_t>>();
		leaderboardScoresDownloadedResults = new Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>();
		leaderboardScoresDownloadedLocalResults = new Dictionary<string, CallResult<LeaderboardScoresDownloaded_t>>();
		leaderboardScoreUploadResults = new Dictionary<string, CallResult<LeaderboardScoreUploaded_t>>();
		uploadQueue = new Queue<LeaderboardUploadQueued>();
		isLeaderboardUploadInProgress = false;
		uploadTimeoutSeconds = 10f;
	}
}

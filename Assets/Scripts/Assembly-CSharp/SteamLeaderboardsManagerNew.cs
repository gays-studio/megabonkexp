using System;
using System.Collections.Generic;
using Assets.Scripts.Steam.LeaderboardsNew;
using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x235A763) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public static void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235ADB4) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	private static void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235B3DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void MenuOpened()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235B66B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void QueueLeaderboardUpload(string leaderboardName, int score, int[] details, bool isFriendsLb)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235B8AB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private static void CheckUploadQueue()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235B496) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void FindLeaderboard(string leaderboardName)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235AB55) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public static void DownloadLeaderboardEntries(string lbName, SteamLeaderboard_t handle, ELeaderboardDataRequest dataRequest, int rangeStart, int rangeEnd)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235BD34) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static void DownloadLeaderboardEntryLocal(string lbName, SteamLeaderboard_t handle)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235BF19) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void UploadLeaderboardScore(string leaderboardName, int score, int[] details, bool isFriendsLb)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235B936) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void TryRefreshLeaderboard(string lbName)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235B726) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static SteamLeaderboardNew GetLeaderboard(string lbName)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235C141) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static bool IsCheater(ulong steamid)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235C231) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void OnLeaderboardReady(SteamLeaderboardNew leaderboard)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x235C34A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void OnLeaderboardFindResult(LeaderboardFindResult_t param, bool bioFailure)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235C5AE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void LeaderboardScoresDownloadedLocal(LeaderboardScoresDownloaded_t param, bool biofailure)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x235C7CE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static void LeaderboardScoreUploaded(LeaderboardScoreUploaded_t param, bool biofailure)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235CA75) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	static SteamLeaderboardsManagerNew()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x235CD36) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Cpp2IlInjected;
using Steamworks;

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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2222C08) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22231E3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void RequestStats()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2223112) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void QueueUpload()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22234EB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void Update()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2223583) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void TryUploadStats()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222393E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnStatUpdated(string arg1, MyStat arg2)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2223B48) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void SetCachedStats()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222375D) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnUserStatsReceived(UserStatsReceived_t param)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2223DA8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static SteamStatsManager()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2223EEC) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

using Cpp2IlInjected;

namespace Assets.Scripts.Steam
{
	public static class SteamAchievementsManager
	{
		public static bool ENABLED;

		private static bool hasQueuedUpload;

		private static float uploadAtTime;

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2220C31) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2220E21) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2220F9F) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void TryUnlockAchievement(string achievementKey)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22210F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void QueueUpload()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22211D3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void TryUploadAchievements()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2221092) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void CheckAchievements()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22212C6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

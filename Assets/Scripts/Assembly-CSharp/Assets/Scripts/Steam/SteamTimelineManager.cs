using Cpp2IlInjected;

namespace Assets.Scripts.Steam
{
	public static class SteamTimelineManager
	{
		public static void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2224028) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22244C8) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnStageStarted()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22248A7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPlayerDied()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2224C28) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (7)) and cannot be created as IL.");
		}

		public static void OnMainMenu()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22243E7) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		private static void OnBossSpawned()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2224C98) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (7)) and cannot be created as IL.");
		}

		private static void OnMiniBoss()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2224D08) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (7)) and cannot be created as IL.");
		}

		private static void OnSwarmStarted()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2224D78) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (7)) and cannot be created as IL.");
		}

		private static void OnFinalSwarmStarted()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2224DE8) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (7)) and cannot be created as IL.");
		}
	}
}

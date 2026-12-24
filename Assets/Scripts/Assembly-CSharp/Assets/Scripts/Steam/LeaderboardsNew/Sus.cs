using Cpp2IlInjected;

namespace Assets.Scripts.Steam.LeaderboardsNew
{
	public static class Sus
	{
		public static bool Check()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222069C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static bool CheckMods(out string reason)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2226205) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}
	}
}

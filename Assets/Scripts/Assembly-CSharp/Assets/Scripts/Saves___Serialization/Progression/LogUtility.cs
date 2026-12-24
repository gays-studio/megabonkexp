using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	public static class LogUtility
	{
		public static int numMaxChallenges;

		public static int GetNumMaxEntries()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222D51B) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static int GetNumUnlockedEntries()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222D5E2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static bool IsEntryUnlocked(EEnemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222D933) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void GetChallengeProgress(EEnemy eEnemy, out float currentChallengeProgress, out int numChallengesClaimed, out int numKills, out int numKillsForNextChallengeTier)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222DA79) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool HasUnclaimedReward(EEnemy eEnemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222DDB3) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
		}

		public static bool HasAnyUnclaimedReward()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222DE82) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public static bool HasClaimedAllRewards(EEnemy eEnemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222E1F3) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetNumChallengeKills(EEnemy eEnemy, int tier)
		{
			throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x222DC31) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int GetReward(EEnemy eEnemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222E353) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

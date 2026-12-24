using Cpp2IlInjected;
using Steamworks;

namespace Assets.Scripts.Steam
{
	public class LeaderboardEntry
	{
		public LeaderboardEntry_t leaderboardEntry;

		public int[] details;

		public LeaderboardEntry(LeaderboardEntry_t leaderboardEntry, int[] details)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x221E987) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		public ECharacter GetCharacter()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x221E9F2) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}
	}
}

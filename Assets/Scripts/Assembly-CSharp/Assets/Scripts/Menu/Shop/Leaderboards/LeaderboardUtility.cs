using System.Collections.Generic;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Cpp2IlInjected;

namespace Assets.Scripts.Menu.Shop.Leaderboards
{
	public static class LeaderboardUtility
	{
		public static List<LeaderboardEntry> GetEntriesKills(bool isGlobal, bool isWeekly, int numToShow)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x220F1A8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static List<LeaderboardEntry> GetEntriesKills(List<LeaderboardEntry> globalEntries, List<LeaderboardEntry> friendsEntries, int numToShow)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220F3AB) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static List<LeaderboardEntry> GetFriendsEntries(SteamLeaderboardNew leaderboard, int numToShow)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x220F8B7) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

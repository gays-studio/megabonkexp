using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;

namespace Assets.Scripts.Menu.Shop.Leaderboards
{
	public static class LeaderboardUtility
	{
		public static List<LeaderboardEntry> GetEntriesKills(bool isGlobal, bool isWeekly, int numToShow)
		{
			SteamLeaderboardNew steamLeaderboardNew = (isWeekly ? SteamLeaderboardsManagerNew.leaderboardKillsWeekly : SteamLeaderboardsManagerNew.leaderboardKillsAllTime);
			if (isGlobal)
			{
				return GetEntriesKills(steamLeaderboardNew.globalEntries, steamLeaderboardNew.friendsEntries, numToShow);
			}
			return GetFriendsEntries(steamLeaderboardNew, numToShow);
		}

		private static List<LeaderboardEntry> GetEntriesKills(List<LeaderboardEntry> globalEntries, List<LeaderboardEntry> friendsEntries, int numToShow)
		{
			List<LeaderboardEntry> list = new List<LeaderboardEntry>();
			List<LeaderboardEntry> list2 = new List<LeaderboardEntry>();
			list2.AddRange(globalEntries);
			list2.AddRange(friendsEntries);
			HashSet<LeaderboardEntry> hashSet = new HashSet<LeaderboardEntry>(friendsEntries);
			list2 = (from g in list2.GroupBy((LeaderboardEntry e) => e.leaderboardEntry.m_steamIDUser)
				select g.OrderByDescending((LeaderboardEntry e) => e.leaderboardEntry.m_nScore).First()).ToList();
			list2.Sort((LeaderboardEntry a, LeaderboardEntry b) => b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore));
			for (int i = 0; i < list2.Count; i++)
			{
				if (hashSet.Contains(list2[i]) || Assets.Scripts.Steam.Leaderboards.CanShowScore(list2[i].leaderboardEntry.m_steamIDUser.m_SteamID, list2[i].leaderboardEntry.m_nScore, list2[i].details, out var _))
				{
					list.Add(list2[i]);
					if (list.Count >= numToShow)
					{
						break;
					}
				}
			}
			return list;
		}

		private static List<LeaderboardEntry> GetFriendsEntries(SteamLeaderboardNew leaderboard, int numToShow)
		{
			List<LeaderboardEntry> list = new List<LeaderboardEntry>();
			for (int i = 0; i < numToShow; i++)
			{
				leaderboard.friendsEntries.Sort((LeaderboardEntry a, LeaderboardEntry b) => b.leaderboardEntry.m_nScore.CompareTo(a.leaderboardEntry.m_nScore));
				if (i >= leaderboard.friendsEntries.Count)
				{
					break;
				}
				list.Add(leaderboard.friendsEntries[i]);
			}
			return list;
		}
	}
}

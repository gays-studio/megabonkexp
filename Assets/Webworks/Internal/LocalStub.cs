using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Webworks.SNetInternal
{
	/// <summary>
	/// Offline answers used when both the self-hosted Webworks server and the
	/// Cloudflare Worker endpoint fail at boot on WebGL. Stats, achievements and
	/// leaderboard scores are kept in PlayerPrefs so local progress survives a reload.
	/// </summary>
	internal static class LocalStub
	{
		const string StatNamesKey = "webworks_stub_stat_names";
		const string AchNamesKey = "webworks_stub_ach_names";

		public static string CreateGuestSession()
		{
			var steamId = PlayerPrefs.GetString("webworks_stub_steamid", "");
			if (string.IsNullOrEmpty(steamId))
			{
				steamId = (76561190000000000UL + (uint)Guid.NewGuid().GetHashCode()).ToString(CultureInfo.InvariantCulture);
				PlayerPrefs.SetString("webworks_stub_steamid", steamId);
			}
			var name = PlayerPrefs.GetString("webworks_stub_name", "Local Player");
			var appId = WebworksConfig.ResolveAppId(0);
			PlayerPrefs.Save();

			var sb = new StringBuilder("{");
			sb.Append("\"sessionToken\":\"local-stub\"");
			sb.Append(",\"steamId\":").Append(WebworksJson.Quote(steamId));
			sb.Append(",\"name\":").Append(WebworksJson.Quote(name));
			sb.Append(",\"appId\":").Append(WebworksJson.Quote(appId));
			sb.Append(",\"linkedAccount\":null}");
			return sb.ToString();
		}

		static string GuestSteamId()
		{
			var id = PlayerPrefs.GetString("webworks_stub_steamid", "");
			if (string.IsNullOrEmpty(id))
			{
				id = (76561190000000000UL + (uint)Guid.NewGuid().GetHashCode()).ToString(CultureInfo.InvariantCulture);
				PlayerPrefs.SetString("webworks_stub_steamid", id);
			}
			return id;
		}

		static string GuestName() { return PlayerPrefs.GetString("webworks_stub_name", "Local Player"); }

		public static string Handle(string method, string path, string body)
		{
			try
			{
				var route = path ?? "";
				var query = "";
				int q = route.IndexOf('?');
				if (q >= 0) { query = route.Substring(q + 1); route = route.Substring(0, q); }

				switch (route)
				{
					case "/UserStats/Stats":
						return method == "POST" ? MergeStats(body) : StatsJson();
					case "/UserStats/Achievements":
						return AchievementsJson();
					case "/UserStats/Achievements/Catalog":
						return "{\"achievements\":[]}";
					case "/UserStats/Leaderboard/Find":
					case "/UserStats/Leaderboard/FindOrCreate":
						return LeaderboardFind(route, query, body);
					case "/UserStats/Leaderboard/Entries":
						return LeaderboardEntries(query);
					case "/UserStats/Leaderboard/Submit":
						return LeaderboardSubmit(body);
					case "/Friends/List":
						return "{\"friends\":[]}";
					case "/Friends/Avatar":
						return "{}";
					case "/User/AuthTicket":
						return "{\"ticket\":\"bG9jYWwtc3R1Yg==\"}";
					case "/User/EncryptedAppTicket":
						return "{\"ticket\":\"\"}";
					case "/User/PersonaState":
						return "{\"state\":\"Online\"}";
				}
				return "{}";
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[Webworks] local stub failed for " + method + " " + path + ": " + ex.Message);
				return "{}";
			}
		}

		static List<string> ReadNames(string key)
		{
			var list = new List<string>();
			var raw = PlayerPrefs.GetString(key, "");
			foreach (var part in raw.Split('\n'))
			{
				var name = part.Trim();
				if (name.Length > 0 && !list.Contains(name)) list.Add(name);
			}
			return list;
		}

		static void AddName(string key, string name)
		{
			if (string.IsNullOrEmpty(name)) return;
			var list = ReadNames(key);
			if (list.Contains(name)) return;
			list.Add(name);
			PlayerPrefs.SetString(key, string.Join("\n", list.ToArray()));
		}

		static string StatsJson()
		{
			var sb = new StringBuilder("{\"stats\":{");
			bool first = true;
			foreach (var name in ReadNames(StatNamesKey))
			{
				if (!first) sb.Append(',');
				first = false;
				sb.Append(WebworksJson.Quote(name)).Append(':').Append(PlayerPrefs.GetFloat("webworks_stub_stat_" + name, 0f).ToString("R", CultureInfo.InvariantCulture));
			}
			return sb.Append("}}").ToString();
		}

		static string MergeStats(string body)
		{
			var d = WebworksJson.Obj(body);
			if (d != null)
			{
				var stats = WebworksJson.Map(d, "stats");
				if (stats != null)
				{
					foreach (var kv in stats)
					{
						if (!(kv.Value is double)) continue;
						AddName(StatNamesKey, kv.Key);
						PlayerPrefs.SetFloat("webworks_stub_stat_" + kv.Key, (float)(double)kv.Value);
					}
				}
				ApplyAchievementChanges(d, "unlocked", 1);
				ApplyAchievementChanges(d, "cleared", 0);
			}
			PlayerPrefs.Save();
			return "{}";
		}

		static void ApplyAchievementChanges(Dictionary<string, object> d, string field, int state)
		{
			var list = WebworksJson.Arr(d, field);
			if (list == null) return;
			foreach (var o in list)
			{
				var name = o as string;
				if (string.IsNullOrEmpty(name)) continue;
				AddName(AchNamesKey, name);
				PlayerPrefs.SetInt("webworks_stub_ach_" + name, state);
			}
		}

		static string AchievementsJson()
		{
			var sb = new StringBuilder("{\"achievements\":[");
			bool first = true;
			int idx = 0;
			foreach (var name in ReadNames(AchNamesKey))
			{
				if (!first) sb.Append(',');
				first = false;
				bool unlocked = PlayerPrefs.GetInt("webworks_stub_ach_" + name, 0) == 1;
				sb.Append("{\"id\":").Append(WebworksJson.Quote(name))
					.Append(",\"name\":").Append(WebworksJson.Quote(name))
					.Append(",\"description\":\"\"")
					.Append(",\"numericId\":").Append(idx++)
					.Append(",\"hidden\":false")
					.Append(",\"unlocked\":").Append(unlocked ? "true" : "false")
					.Append(",\"unlockTime\":0}");
			}
			return sb.Append("]}").ToString();
		}

		static Dictionary<string, string> ParseQuery(string query)
		{
			var d = new Dictionary<string, string>();
			if (string.IsNullOrEmpty(query)) return d;
			foreach (var part in query.Split('&'))
			{
				int eq = part.IndexOf('=');
				if (eq <= 0) continue;
				d[Uri.UnescapeDataString(part.Substring(0, eq))] = Uri.UnescapeDataString(part.Substring(eq + 1));
			}
			return d;
		}

		static string QueryValue(string query, string key)
		{
			string v;
			return ParseQuery(query).TryGetValue(key, out v) ? v : "";
		}

		static string LeaderboardFind(string route, string query, string body)
		{
			string name;
			if (route.EndsWith("FindOrCreate", StringComparison.Ordinal))
			{
				var d = WebworksJson.Obj(body);
				name = WebworksJson.Str(d, "name") ?? "";
			}
			else
			{
				name = QueryValue(query, "name");
			}
			return "{\"found\":true,\"name\":" + WebworksJson.Quote(name) + ",\"sort\":\"descending\",\"display\":\"numeric\",\"entryCount\":1}";
		}

		static int LeaderboardScore(string name)
		{
			return PlayerPrefs.GetInt("webworks_stub_board_" + name, 0);
		}

		static string LeaderboardEntries(string query)
		{
			var name = QueryValue(query, "name");
			int score = LeaderboardScore(name);
			return "{\"entries\":[{\"steamId\":\"" + GuestSteamId() + "\",\"name\":" + WebworksJson.Quote(GuestName())
				+ ",\"globalRank\":1,\"score\":" + score.ToString(CultureInfo.InvariantCulture) + "}]}";
		}

		static string LeaderboardSubmit(string body)
		{
			var d = WebworksJson.Obj(body);
			var name = WebworksJson.Str(d, "name") ?? "";
			int score = WebworksJson.Int(d, "score");
			int old = LeaderboardScore(name);
			bool changed = score != old;
			if (changed)
			{
				PlayerPrefs.SetInt("webworks_stub_board_" + name, score);
				PlayerPrefs.Save();
			}
			return "{\"score\":" + score.ToString(CultureInfo.InvariantCulture)
				+ ",\"changed\":" + (changed ? "true" : "false")
				+ ",\"newGlobalRank\":1,\"oldGlobalRank\":1}";
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Utility;
using Steamworks;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public static class MyStats
	{
		private static bool hasUnsavedChanges;

		public static Action<string, MyStat> A_StatUpdated;

		private static float nextSaveTimeReady;

		private static float saveCooldown;

		public static void Init()
		{
			if (SaveManager.loaded)
			{
				OnProgressionLoaded();
			}
			SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(OnProgressionLoaded));
			SaveManager.A_ProgressionSaved = (Action)Delegate.Combine(SaveManager.A_ProgressionSaved, new Action(OnProgressionSaved));
			MyTime.A_Pause = (Action<bool>)Delegate.Combine(MyTime.A_Pause, new Action<bool>(OnPause));
		}

		public static void Cleanup()
		{
			SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(OnProgressionLoaded));
			SaveManager.A_ProgressionSaved = (Action)Delegate.Remove(SaveManager.A_ProgressionSaved, new Action(OnProgressionSaved));
			MyTime.A_Pause = (Action<bool>)Delegate.Remove(MyTime.A_Pause, new Action<bool>(OnPause));
		}

		public static void AddValue(EMyStat statName, float value)
		{
			AddValue(TrackStats.GetStatString(statName), value);
		}

		public static void AddValue(string statName, float value)
		{
			Dictionary<string, MyStat> stats = SaveManager.Instance.stats.stats;
			if (!stats.TryGetValue(statName, out var value2))
			{
				value2 = new MyStat(statName, 0f);
				stats.Add(statName, value2);
			}
			SetValueInternal(statName, value2, value2.value + value);
		}

		private static void SetValueInternal(string statName, MyStat stat, float value)
		{
			if (value < stat.value)
			{
				throw new Exception($"Stats should only increment: tried to set '{statName}' to {value}, but current is {stat.value}");
			}
			stat.value = value;
			hasUnsavedChanges = true;
			A_StatUpdated?.Invoke(statName, stat);
		}

		public static void SetValueForce(string statName, float value)
		{
			if (!SaveManager.Instance.stats.stats.ContainsKey(statName))
			{
				SaveManager.Instance.stats.stats.Add(statName, new MyStat(statName, 0f));
			}
			SaveManager.Instance.stats.stats[statName].value = value;
			hasUnsavedChanges = true;
			A_StatUpdated?.Invoke(statName, SaveManager.Instance.stats.stats[statName]);
		}

		public static bool HasStat(string statName)
		{
			return SaveManager.Instance.stats.stats.ContainsKey(statName);
		}

		public static float GetStat(string statName)
		{
			if (!SaveManager.Instance.stats.stats.ContainsKey(statName))
			{
				return 0f;
			}
			return SaveManager.Instance.stats.stats[statName].value;
		}

		private static void OnProgressionLoaded()
		{
			hasUnsavedChanges = false;
		}

		private static void OnProgressionSaved()
		{
			hasUnsavedChanges = false;
		}

		private static void OnPause(bool paused)
		{
			if (Time.time < nextSaveTimeReady)
			{
				hasUnsavedChanges = true;
			}
			else if (paused && hasUnsavedChanges)
			{
				nextSaveTimeReady = Time.time + saveCooldown;
				SaveManager.Instance.SaveStats();
			}
		}

		public static void SynToSteamStats()
		{
			foreach (KeyValuePair<string, MyStat> stat in SaveManager.Instance.stats.stats)
			{
				string key = stat.Key;
				if (SteamUserStats.GetStat(key, out int pData))
				{
					float stat2 = GetStat(key);
					float num = pData;
					if (num > stat2)
					{
						SetValueForce(key, num);
					}
				}
			}
		}

		static MyStats()
		{
			saveCooldown = 5f;
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Stats
{
	public class StatInventory
	{
		public Dictionary<EStat, List<StatModifier>> permanentChanges = new Dictionary<EStat, List<StatModifier>>();

		public Dictionary<EStat, List<TemporaryStat>> temporaryChanges = new Dictionary<EStat, List<TemporaryStat>>();

		public Dictionary<string, StatModifier> movingStats = new Dictionary<string, StatModifier>();

		public static Action<EStat> A_StatsChanged;

		private HashSet<EStat> refreshStats = new HashSet<EStat>();

		public void ChangeStat(StatModifier stat, bool permanent, float timeout, bool addToShrineLog)
		{
			if (permanent)
			{
				if (!permanentChanges.ContainsKey(stat.stat))
				{
					permanentChanges.Add(stat.stat, new List<StatModifier>());
				}
				permanentChanges[stat.stat].Add(stat);
				if (addToShrineLog && UiManager.Instance != null)
				{
					UiManager.Instance.shrineLogs.AddLog(stat, isNew: true);
				}
			}
			else
			{
				if (!temporaryChanges.ContainsKey(stat.stat))
				{
					temporaryChanges.Add(stat.stat, new List<TemporaryStat>());
				}
				TemporaryStat item = new TemporaryStat(stat, MyTime.time + timeout);
				temporaryChanges[stat.stat].Add(item);
			}
			refreshStats.Add(stat.stat);
		}

		public void ChangeMovingStat(string name, StatModifier statModifier)
		{
			movingStats[name] = statModifier;
			refreshStats.Add(statModifier.stat);
		}

		public void RemoveMovingStat(string name)
		{
			if (movingStats.ContainsKey(name))
			{
				EStat stat = movingStats[name].stat;
				movingStats.Remove(name);
				refreshStats.Add(stat);
			}
		}

		public void Tick()
		{
			if (temporaryChanges.Count > 0)
			{
				List<EStat> list = new List<EStat>();
				foreach (KeyValuePair<EStat, List<TemporaryStat>> temporaryChange in temporaryChanges)
				{
					EStat key = temporaryChange.Key;
					List<TemporaryStat> value = temporaryChange.Value;
					for (int num = value.Count - 1; num >= 0; num--)
					{
						if (MyTime.time >= value[num].expirationTime)
						{
							value.RemoveAt(num);
							refreshStats.Add(key);
						}
					}
					if (value.Count <= 0)
					{
						list.Add(key);
					}
				}
				foreach (EStat item in list)
				{
					temporaryChanges.Remove(item);
				}
			}
			if (refreshStats.Count > 0)
			{
				foreach (EStat refreshStat in refreshStats)
				{
					A_StatsChanged?.Invoke(refreshStat);
				}
				refreshStats = new HashSet<EStat>();
			}
		}

		public StatInventory()
		{
		}
	}
}

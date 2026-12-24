using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;

namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
	[Serializable]
	public class StatsSaveFile
	{
		public Dictionary<string, MyStat> stats;

		public Dictionary<EEnemy, EnemyLog> enemyLogs;

		public Dictionary<ESpeedrunTime, float> times;

		public void Init()
		{
			foreach (EMyStat value in Enum.GetValues(typeof(EMyStat)))
			{
				if (!stats.ContainsKey(value.ToString()))
				{
					stats.Add(value.ToString(), new MyStat(value.ToString(), 0f));
				}
			}
			foreach (ESpeedrunTime value2 in Enum.GetValues(typeof(ESpeedrunTime)))
			{
				if (!times.ContainsKey(value2))
				{
					times.Add(value2, 0f);
				}
			}
		}

		public StatsSaveFile()
		{
			stats = new Dictionary<string, MyStat>();
			enemyLogs = new Dictionary<EEnemy, EnemyLog>();
			times = new Dictionary<ESpeedrunTime, float>();
		}
	}
}

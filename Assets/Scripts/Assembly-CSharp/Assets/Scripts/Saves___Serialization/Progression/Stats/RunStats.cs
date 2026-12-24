using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression.Stats
{
	public static class RunStats
	{
		private static Dictionary<string, float> stats;

		public static Dictionary<string, DamageSource> damageSources;

		public static List<MyAchievement> achievements;

		public static Action<string, float> A_StatChange;

		public static void Init()
		{
			GameManager.A_RunStarted = (Action)Delegate.Combine(GameManager.A_RunStarted, new Action(OnNewRun));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Combine(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
		}

		public static void Cleanup()
		{
			GameManager.A_RunStarted = (Action)Delegate.Remove(GameManager.A_RunStarted, new Action(OnNewRun));
			Enemy.A_Damage = (Action<Enemy, DamageContainer>)Delegate.Remove(Enemy.A_Damage, new Action<Enemy, DamageContainer>(OnEnemyDamaged));
		}

		private static void OnNewRun()
		{
			Reset();
		}

		private static void Reset()
		{
			stats = new Dictionary<string, float>();
			damageSources = new Dictionary<string, DamageSource>(64);
			achievements = new List<MyAchievement>();
			Enemy.deaths = 0;
		}

		public static void AddValue(EMyStat stat, int value)
		{
			AddValue(TrackStats.GetStatString(stat), value);
		}

		public static int GetStat(EMyStat stat)
		{
			return GetStat(TrackStats.GetStatString(stat));
		}

		public static void AddValue(string stat, int value)
		{
			if (!stats.TryGetValue(stat, out var value2))
			{
				value2 = 0f;
				stats.Add(stat, value2);
			}
			value2 += (float)value;
			stats[stat] = value2;
			A_StatChange?.Invoke(stat, value2);
		}

		public static int GetStat(string stat)
		{
			if (!stats.ContainsKey(stat))
			{
				return 0;
			}
			return Mathf.RoundToInt(stats[stat]);
		}

		public static void AddAchievement(MyAchievement achievement)
		{
			achievements.Add(achievement);
		}

		private static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			if (!damageSources.TryGetValue(dc.damageSource, out var value))
			{
				value = new DamageSource(dc.damageSource, MyTime.time);
				damageSources.Add(dc.damageSource, value);
			}
			value.AddDamage(dc.damage);
		}

		static RunStats()
		{
			stats = new Dictionary<string, float>();
			damageSources = new Dictionary<string, DamageSource>(64);
			achievements = new List<MyAchievement>();
		}
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2236A40) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2236C20) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void OnNewRun()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2236D9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void Reset()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2236E4E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void AddValue(EMyStat stat, int value)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2236F99) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int GetStat(EMyStat stat)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2237195) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void AddValue(string stat, int value)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2237068) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public static int GetStat(string stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22371F4) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void AddAchievement(MyAchievement achievement)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22373F1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2237544) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static RunStats()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22376C2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

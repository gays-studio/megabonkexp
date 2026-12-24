using System;
using Cpp2IlInjected;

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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222FC66) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x223352D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public static void AddValue(EMyStat statName, float value)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2235EAF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void AddValue(string statName, float value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22360B9) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void SetValueInternal(string statName, MyStat stat, float value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223622C) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void SetValueForce(string statName, float value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222B890) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool HasStat(string statName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2236361) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static float GetStat(string statName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x222F0D5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnProgressionLoaded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2235E0B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnProgressionSaved()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223647B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPause(bool paused)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2236500) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void SynToSteamStats()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2236752) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		static MyStats()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22369AE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

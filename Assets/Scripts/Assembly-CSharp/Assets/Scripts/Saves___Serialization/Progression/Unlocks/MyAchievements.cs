using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data.Progression;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.Progression.Unlocks
{
	public static class MyAchievements
	{
		public static bool testUnlockEverything;

		private static bool hasUnsavedChanges;

		public static Action<MyAchievement> A_Unlocked;

		public static Action<string> A_TryUnlock;

		private static Dictionary<string, List<MyAchievement>> statTrackers;

		private static bool startedTracking;

		public static int fakeCharacters;

		public static int fakeWeapons;

		public static int fakeItems;

		public static int fakeMaps;

		public static int fakeTomes;

		public static int fakeAchievements;

		private static HashSet<MyStat> queuedStatNames;

		private static float statTrackersCooldown;

		private static float nextStatTrackersCheck;

		private static float nextSaveTimeReady;

		private static float saveCooldown;

		public static bool IsTestUnlockEverything()
		{
			return 0 != 0;
		}

		public static void Init()
		{
			throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22300A7) is corrupt (FieldRead is null) and cannot be created as IL.");
		}

		public static void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22337DD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private static void TryStartStatTracking()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223D717) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		public static bool TryUnlock(string unlockName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223C37B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool AreAchievementsDisabled()
		{
			return 0 != 0;
		}

		private static void OnStatUpdated(string statName, MyStat stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223DE25) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223E040) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsAchievementDone(string achName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223E7E5) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool CheckAchievementValue(string achievementName, int value)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223E98D) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'achievementName' (function parameter, type System.String)}) and cannot be created as IL.");
		}

		public static int GetAchievementTargetValue(string achName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223EA9F) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'achName' (function parameter, type System.String)}) and cannot be created as IL.");
		}

		public static float GetAchievementTargetValueFloat(string achName)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223EAFF) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'achName' (function parameter, type System.String)}) and cannot be created as IL.");
		}

		public static bool IsUnlocked(UnlockableBase unlockable, out string requirementsString)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223EBFF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsUnlocked(MyAchievement myAchievement)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223DD7E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static bool IsUnlockedInternalNameAch(string achName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F39E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static bool IsUnlocked(string unlockName)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F245) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsPurchased(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F055) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool IsAvailable(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223F421) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static bool IsActivated(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F4C6) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool CanToggleActivation(UnlockableBase unlockable)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223F74D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private static void OnProgressionSaved()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F93B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnProgressionLoaded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223F9AB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnDataLoaded()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223FA0B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private static void OnPause(bool paused)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223FA80) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static int NumCompletedAchievements()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223FC1B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static int NumTotalAchievements()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223FD58) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static bool AreAllQuestsCompleted()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x223FEC5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public static void SyncToSteamAchievements()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x223FF80) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public static void GetAchievementTypeProgress(EAchievementType achievementType, out int completed, out int total, out int unclaimed)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x223A908) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static MyAchievements()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x224015E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.Progression;
using Assets.Scripts._Data.ShopItems;
using Steamworks;
using UnityEngine;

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
			return false;
		}

		public static void Init()
		{
			TryStartStatTracking();
			MyStats.A_StatUpdated = (Action<string, MyStat>)Delegate.Combine(MyStats.A_StatUpdated, new Action<string, MyStat>(OnStatUpdated));
			SaveManager.A_ProgressionSaved = (Action)Delegate.Combine(SaveManager.A_ProgressionSaved, new Action(OnProgressionSaved));
			SaveManager.A_SavesLoaded = (Action)Delegate.Combine(SaveManager.A_SavesLoaded, new Action(OnProgressionLoaded));
			DataManager.A_DataLoaded = (Action)Delegate.Combine(DataManager.A_DataLoaded, new Action(OnDataLoaded));
			MyTime.A_Pause = (Action<bool>)Delegate.Combine(MyTime.A_Pause, new Action<bool>(OnPause));
		}

		public static void Cleanup()
		{
			MyStats.A_StatUpdated = (Action<string, MyStat>)Delegate.Remove(MyStats.A_StatUpdated, new Action<string, MyStat>(OnStatUpdated));
			SaveManager.A_ProgressionSaved = (Action)Delegate.Remove(SaveManager.A_ProgressionSaved, new Action(OnProgressionSaved));
			SaveManager.A_SavesLoaded = (Action)Delegate.Remove(SaveManager.A_SavesLoaded, new Action(OnProgressionLoaded));
			DataManager.A_DataLoaded = (Action)Delegate.Remove(DataManager.A_DataLoaded, new Action(OnDataLoaded));
			MyTime.A_Pause = (Action<bool>)Delegate.Remove(MyTime.A_Pause, new Action<bool>(OnPause));
		}

		private static void TryStartStatTracking()
		{
			if (DataManager.Instance == null || !SaveManager.loaded || startedTracking)
			{
				return;
			}
			startedTracking = true;
			foreach (MyAchievement unsortedAchievement in DataManager.Instance.unsortedAchievements)
			{
				if (!IsUnlocked(unsortedAchievement) && unsortedAchievement.IsTrackingStat() && MyStats.GetStat(unsortedAchievement.statName) >= (float)unsortedAchievement.targetValue)
				{
					TryUnlock(unsortedAchievement.internalName);
				}
				if (unsortedAchievement.IsTrackingStat() && !SaveManager.Instance.progression.achievements.Contains(unsortedAchievement.internalName))
				{
					string statName = unsortedAchievement.statName;
					if (!statTrackers.ContainsKey(statName))
					{
						statTrackers.Add(statName, new List<MyAchievement>());
					}
					statTrackers[statName].Add(unsortedAchievement);
				}
			}
		}

		public static bool TryUnlock(string unlockName)
		{
			if (AreAchievementsDisabled())
			{
				return false;
			}
			if (SaveManager.Instance.progression.achievements.Contains(unlockName))
			{
				return false;
			}
			MyAchievement achievement = DataManager.Instance.GetAchievement(unlockName);
			if (achievement == null)
			{
				return false;
			}
			SaveManager.Instance.progression.CompleteAchievement(achievement);
			hasUnsavedChanges = true;
			A_TryUnlock?.Invoke(unlockName);
			A_Unlocked?.Invoke(achievement);
			return true;
		}

		private static bool AreAchievementsDisabled()
		{
			return false;
		}

		private static void OnStatUpdated(string statName, MyStat stat)
		{
			if (statTrackers.ContainsKey(statName))
			{
				queuedStatNames.Add(stat);
			}
		}

		public static void Update()
		{
			if (queuedStatNames.Count <= 0 || Time.time <= nextStatTrackersCheck)
			{
				return;
			}
			nextStatTrackersCheck = Time.time + statTrackersCooldown;
			List<MyStat> list = queuedStatNames.ToList();
			queuedStatNames.Clear();
			foreach (MyStat item in list)
			{
				List<MyAchievement> list2 = new List<MyAchievement>();
				foreach (MyAchievement item2 in statTrackers[item.name])
				{
					if (item.value >= (float)item2.targetValue)
					{
						TryUnlock(item2.internalName);
						list2.Add(item2);
					}
				}
				foreach (MyAchievement item3 in list2)
				{
					statTrackers[item.name].Remove(item3);
				}
				if (statTrackers[item.name].Count == 0)
				{
					statTrackers.Remove(item.name);
				}
			}
		}

		public static bool IsAchievementDone(string achName)
		{
			if (IsTestUnlockEverything())
			{
				return true;
			}
			return SaveManager.Instance.progression.achievements.Contains(achName);
		}

		public static bool CheckAchievementValue(string achievementName, int value)
		{
			MyAchievement achievement = DataManager.Instance.GetAchievement(achievementName);
			if (achievement == null)
			{
				MyLogger.LogError("Achievement is null... ach: " + achievementName);
				return false;
			}
			if (!achievement.IsUsingTargetValue())
			{
				MyLogger.LogError("Achievement isn't tracking value... ach: " + achievementName);
				return false;
			}
			return value >= achievement.targetValue;
		}

		public static int GetAchievementTargetValue(string achName)
		{
			return DataManager.Instance.GetAchievement(achName).targetValue;
		}

		public static float GetAchievementTargetValueFloat(string achName)
		{
			return DataManager.Instance.GetAchievement(achName).targetValueFloat;
		}

		public static bool IsUnlocked(UnlockableBase unlockable, out string requirementsString)
		{
			requirementsString = "";
			if (IsTestUnlockEverything())
			{
				return true;
			}
			if (!unlockable.isEnabled)
			{
				requirementsString = "Available in the full release";
				return false;
			}
			requirementsString = "";
			MyAchievement unlockRequirement = unlockable.GetUnlockRequirement();
			UnlockableBase unlockableRequirement = unlockable.GetUnlockableRequirement();
			bool result = true;
			if (unlockRequirement != null)
			{
				string text = MyColorUtility.requirementCompletedColor;
				if (!IsUnlocked(unlockRequirement))
				{
					text = MyColorUtility.requirementMissingColor;
					result = false;
				}
				requirementsString = requirementsString + "<color=" + text + ">* " + unlockRequirement.GetUnlockRequirement() + "\n";
			}
			if (unlockableRequirement != null)
			{
				string text2 = MyColorUtility.requirementCompletedColor;
				if (!IsPurchased(unlockableRequirement))
				{
					text2 = MyColorUtility.requirementMissingColor;
					result = false;
				}
				requirementsString = requirementsString + "<color=" + text2 + ">* Purchase " + unlockableRequirement.GetUnlockableTypeDisplayString() + " - " + unlockableRequirement.GetName() + "\n";
			}
			return result;
		}

		public static bool IsUnlocked(MyAchievement myAchievement)
		{
			if (myAchievement == null)
			{
				return true;
			}
			if (IsTestUnlockEverything())
			{
				return true;
			}
			if (!myAchievement.isEnabled)
			{
				return true;
			}
			return IsUnlocked(myAchievement.internalName);
		}

		public static bool IsUnlockedInternalNameAch(string achName)
		{
			return IsUnlocked(achName);
		}

		private static bool IsUnlocked(string unlockName)
		{
			if (IsTestUnlockEverything())
			{
				return true;
			}
			return SaveManager.Instance.progression.achievements.Contains(unlockName);
		}

		public static bool IsPurchased(UnlockableBase unlockable)
		{
			if (IsTestUnlockEverything())
			{
				return true;
			}
			if (unlockable == null)
			{
				return false;
			}
			if (unlockable.GetPrice() <= 0)
			{
				return true;
			}
			return SaveManager.Instance.progression.purchases.Contains(unlockable.GetInternalName());
		}

		public static bool IsAvailable(UnlockableBase unlockable)
		{
			if (!IsPurchased(unlockable))
			{
				return false;
			}
			if (!IsActivated(unlockable))
			{
				return false;
			}
			string requirementsString;
			return IsUnlocked(unlockable, out requirementsString);
		}

		public static bool IsActivated(UnlockableBase unlockable)
		{
			if (IsTestUnlockEverything())
			{
				return true;
			}
			if (unlockable == null)
			{
				return false;
			}
			if (!unlockable.isEnabled)
			{
				return false;
			}
			if ((unlockable.GetPrice() <= 0 || unlockable.GetUnlockRequirement() == null) && !unlockable.canAlwaysToggle)
			{
				return true;
			}
			return !SaveManager.Instance.progression.inactivated.Contains(unlockable.GetInternalName());
		}

		public static bool CanToggleActivation(UnlockableBase unlockable)
		{
			if (unlockable == null)
			{
				return false;
			}
			if (!SaveManager.Instance.progression.HasShopItem(EShopItem.Toggler))
			{
				return false;
			}
			if (unlockable.canAlwaysToggle)
			{
				return true;
			}
			if (unlockable.GetPrice() <= 0)
			{
				return false;
			}
			if (unlockable.GetUnlockRequirement() == null)
			{
				return false;
			}
			if (unlockable is CharacterData)
			{
				return false;
			}
			if (unlockable is HatData)
			{
				return false;
			}
			return true;
		}

		private static void OnProgressionSaved()
		{
			hasUnsavedChanges = false;
		}

		private static void OnProgressionLoaded()
		{
			TryStartStatTracking();
		}

		private static void OnDataLoaded()
		{
			TryStartStatTracking();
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
				SaveManager.Instance.SaveProgression();
			}
		}

		public static int NumCompletedAchievements()
		{
			return SaveManager.Instance.progression.achievements.Count;
		}

		public static int NumTotalAchievements()
		{
			int num = 0;
			for (int i = 0; i < DataManager.Instance.unsortedAchievements.Count; i++)
			{
				MyAchievement myAchievement = DataManager.Instance.unsortedAchievements[i];
				if (myAchievement.isEnabled && !myAchievement.IsHiddenInMenus())
				{
					num++;
				}
			}
			return num;
		}

		public static bool AreAllQuestsCompleted()
		{
			return NumCompletedAchievements() >= NumTotalAchievements();
		}

		public static void SyncToSteamAchievements()
		{
			foreach (MyAchievement unsortedAchievement in DataManager.Instance.unsortedAchievements)
			{
				if (SteamUserStats.GetAchievement(unsortedAchievement.internalName, out var pbAchieved) && pbAchieved)
				{
					TryUnlock(unsortedAchievement.internalName);
				}
			}
		}

		public static void GetAchievementTypeProgress(EAchievementType achievementType, out int completed, out int total, out int unclaimed)
		{
			List<MyAchievement> source = DataManager.Instance.unsortedAchievements.Where((MyAchievement a) => a.achievementType == achievementType && a.isEnabled && a.IsVisible()).ToList();
			total = source.Count;
			completed = source.Count((MyAchievement a) => IsUnlocked(a.internalName));
			unclaimed = source.Count((MyAchievement a) => IsUnlocked(a.internalName) && !SaveManager.Instance.progression.claimedAchievements.Contains(a.internalName));
		}

		static MyAchievements()
		{
			testUnlockEverything = false;
			statTrackers = new Dictionary<string, List<MyAchievement>>();
			fakeCharacters = 0;
			fakeWeapons = 0;
			fakeItems = 0;
			fakeMaps = 0;
			fakeTomes = 0;
			fakeAchievements = 0;
			queuedStatNames = new HashSet<MyStat>();
			statTrackersCooldown = 1f;
			saveCooldown = 5f;
		}
	}
}

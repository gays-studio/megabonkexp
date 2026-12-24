using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Progression;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Saves___Serialization.Progression.Achievements
{
	[CreateAssetMenu(menuName = "Me/Progression/Unlock", order = 1)]
	public class MyAchievement : ScriptableObject, IComparable<MyAchievement>
	{
		public LocalizedString localizedName;

		public LocalizedString localizedDescription;

		public bool isEnabled;

		public bool isHidden;

		[HideInInspector]
		public string internalName;

		public string statName;

		public int targetValue;

		public float targetValueFloat;

		public string targetValueString;

		public Texture icon;

		public int sortingOrder;

		public EAchievementDifficulty difficulty;

		public EAchievementType achievementType;

		public List<LocalizationKey> serializedLocalizationKeys;

		public int achIteration;

		public bool useIterations;

		public UnlockableBase unlockable { get; private set; }

		public string GetUnlockDescription()
		{
			if (localizedDescription.IsEmpty)
			{
				return "";
			}
			if (GetKeys() != null && GetKeys().Count > 0)
			{
				return localizedDescription.GetLocalizedString(GetKeys());
			}
			return localizedDescription.GetLocalizedString();
		}

		public virtual string GetDisplayName()
		{
			if (localizedName == null || localizedName.IsEmpty)
			{
				return unlockable.GetName();
			}
			string localizedString = localizedName.GetLocalizedString();
			if (useIterations)
			{
				return localizedString + $" {achIteration + 1}";
			}
			return localizedString;
		}

		private Dictionary<string, string> GetKeys()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (IsUsingTargetValue())
			{
				if (targetValueFloat != 0f)
				{
					dictionary.Add("value", targetValueFloat.ToString());
				}
				else if (!string.IsNullOrEmpty(targetValueString))
				{
					dictionary.Add("value", targetValueString);
				}
				else
				{
					dictionary.Add("value", targetValue.ToString("N0"));
				}
			}
			foreach (LocalizationKey serializedLocalizationKey in serializedLocalizationKeys)
			{
				dictionary.Add(serializedLocalizationKey.key, serializedLocalizationKey.localizedValue.GetLocalizedString());
			}
			return dictionary;
		}

		public Texture GetIcon()
		{
			if (unlockable != null)
			{
				return unlockable.GetIcon();
			}
			return icon;
		}

		public bool IsUsingTargetValue()
		{
			if (targetValue == 0 && targetValueFloat == 0f)
			{
				return !string.IsNullOrEmpty(targetValueString);
			}
			return true;
		}

		public bool IsTrackingStat()
		{
			return !string.IsNullOrEmpty(statName);
		}

		public virtual string GetUnlockRequirement()
		{
			return GetUnlockDescription();
		}

		public string GetUnlockedString()
		{
			if (unlockable == null)
			{
				return "";
			}
			return "<sprite name=unlock> " + unlockable.GetUnlockableTypeDisplayString() + " - " + unlockable.GetName();
		}

		public string GetRewardString()
		{
			return $"<size=110%><sprite name=silver></size> {GetSilverReward()} {LocalizationUtility.GetLocalizedStringReference("Other", "SILVER").GetLocalizedString()}";
		}

		public void SetUnlockable(UnlockableBase unlockable)
		{
			this.unlockable = unlockable;
		}

		public bool IsCompleted()
		{
			return MyAchievements.IsUnlocked(this);
		}

		public bool IsClaimed()
		{
			return SaveManager.Instance.progression.claimedAchievements.Contains(internalName);
		}

		public float GetProgress()
		{
			if (string.IsNullOrEmpty(statName))
			{
				if (!IsCompleted())
				{
					return 0f;
				}
				return 1f;
			}
			return Mathf.Clamp01(MyStats.GetStat(statName) / (float)targetValue);
		}

		public int GetCurrentValue()
		{
			if (string.IsNullOrEmpty(statName))
			{
				if (!IsCompleted())
				{
					return 0;
				}
				return 1;
			}
			return Mathf.RoundToInt(MyStats.GetStat(statName));
		}

		public bool IsHiddenInMenus()
		{
			if (isHidden)
			{
				return !IsCompleted();
			}
			return false;
		}

		private void OnValidate()
		{
			internalName = base.name;
		}

		public bool IsVisible()
		{
			if (!isEnabled)
			{
				return false;
			}
			if (isHidden && !IsCompleted())
			{
				return false;
			}
			if (achievementType == EAchievementType.Skins)
			{
				SkinData skinData = unlockable as SkinData;
				if (!MyAchievements.IsUnlocked(DataManager.Instance.GetCharacterData(skinData.character), out var _))
				{
					return false;
				}
			}
			if (achievementType == EAchievementType.Challenges)
			{
				ChallengeData challengeData = (ChallengeData)this;
				if (!MyAchievements.IsUnlocked(DataManager.Instance.GetMap(challengeData.map), out var _))
				{
					return false;
				}
				return SaveManager.Instance.progression.menuMeta.GetMapProgress(challengeData.map).IsTierCompleted(challengeData.tier);
			}
			return true;
		}

		public bool IsUnlocked()
		{
			return MyAchievements.IsUnlocked(this);
		}

		public int GetSilverReward()
		{
			switch (difficulty)
			{
			case EAchievementDifficulty.Easy:
				return 1;
			case EAchievementDifficulty.Medium:
				return 2;
			case EAchievementDifficulty.Hard:
				return 4;
			case EAchievementDifficulty.Cooked:
				return 8;
			default:
				return 1;
			}
		}

		public virtual int CompareTo(MyAchievement other)
		{
			if ((object)this == other)
			{
				return 0;
			}
			if ((object)other == null)
			{
				return 1;
			}
			if (sortingOrder != other.sortingOrder)
			{
				return sortingOrder.CompareTo(other.sortingOrder);
			}
			if (unlockable != null && other.unlockable != null)
			{
				int num = unlockable.CompareTo(other.unlockable);
				if (num != 0)
				{
					return num;
				}
			}
			int num2 = string.Compare(internalName, other.internalName, StringComparison.Ordinal);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = GetSilverReward().CompareTo(other.GetSilverReward());
			if (num3 != 0)
			{
				return num3;
			}
			return sortingOrder.CompareTo(other.sortingOrder);
		}
	}
}

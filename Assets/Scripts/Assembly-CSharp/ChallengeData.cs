using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(menuName = "Me/Progression/Challenge", order = 1)]
public class ChallengeData : MyAchievement
{
	[Header("Challenge")]
	public EMap map;

	public int tier;

	public float silverMultiplier = 1f;

	public string suggestionAuthor;

	public int requiresNumChallengesCompleted;

	public ChallengeData prerequisiteChallenge;

	public ChallengeModifier[] challengeModifiers;

	public ChallengeWinCondition winCondition;

	public override string GetDisplayName()
	{
		if (localizedName == null || localizedName.IsEmpty)
		{
			return base.unlockable.GetName();
		}
		string localizedString = localizedName.GetLocalizedString();
		if (tier > 0)
		{
			return localizedString + $" {tier + 1}";
		}
		return localizedString;
	}

	public override string GetUnlockRequirement()
	{
		LocalizedString localizedStringReference = LocalizationUtility.GetLocalizedStringReference("Other", "TIER_SMART");
		string localizedString = localizedStringReference.GetLocalizedString(new Dictionary<string, string> {
		{
			"tier",
			(tier + 1).ToString()
		} });
		return "[" + DataManager.Instance.GetMap(map).GetName() + " " + localizedString + " - " + GetDisplayName();
	}

	public bool CanShow()
	{
		if (prerequisiteChallenge != null && !MyAchievements.IsUnlocked(prerequisiteChallenge))
		{
			return false;
		}
		return (int)MyStats.GetStat(EMyStat.challengesCompleted.ToString()) >= requiresNumChallengesCompleted;
	}

	public string GetSilverMultiplier()
	{
		return MyStringUtil.ShowOnlyDecimals(silverMultiplier);
	}

	public override int CompareTo(MyAchievement otherAch)
	{
		ChallengeData challengeData = (ChallengeData)otherAch;
		if (challengeData == null)
		{
			return base.CompareTo(otherAch);
		}
		if (object.ReferenceEquals(this, challengeData))
		{
			return 0;
		}
		int num = map.CompareTo(challengeData.map);
		if (num != 0)
		{
			return num;
		}
		num = tier.CompareTo(challengeData.tier);
		if (num != 0)
		{
			return num;
		}
		num = sortingOrder.CompareTo(challengeData.sortingOrder);
		if (num != 0)
		{
			return num;
		}
		return string.Compare(internalName, challengeData.internalName, StringComparison.Ordinal);
	}
}

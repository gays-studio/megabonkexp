using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Progression/Challenge", order = 1)]
public class ChallengeData : MyAchievement
{
	[Header("Challenge")]
	public EMap map;

	public int tier;

	public float silverMultiplier;

	public string suggestionAuthor;

	public int requiresNumChallengesCompleted;

	public ChallengeData prerequisiteChallenge;

	public ChallengeModifier[] challengeModifiers;

	public ChallengeWinCondition winCondition;

	public override string GetDisplayName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BC042) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type ChallengeData)}) and cannot be created as IL.");
	}

	public override string GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BC1B5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public bool CanShow()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BC462) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public string GetSilverMultiplier()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BC51A) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public override int CompareTo(MyAchievement otherAch)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BC566) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ChallengeData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BC6A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

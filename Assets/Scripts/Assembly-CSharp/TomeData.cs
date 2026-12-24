using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Tome", order = 1)]
public class TomeData : UnlockableBase, IUpgradable
{
	public ETome eTome;

	[TextArea]
	public string description;

	public StatModifier statModifier;

	public Texture icon;

	public UpgradeData upgradeData;

	[Header("Unlocks")]
	public MyAchievement AchievementRequirement;

	public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21BE4DD) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public override string GetDescription()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21BE5CE) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE694) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE6A4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE6B2) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE71C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE77A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type TomeData)}) and cannot be created as IL.");
	}

	public int GetLevel()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE7CB) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type TomeData)}) and cannot be created as IL.");
	}

	public int GetMaxLevel()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE7F2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public List<StatModifier> GetUpgradeOffer(ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21BE84F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

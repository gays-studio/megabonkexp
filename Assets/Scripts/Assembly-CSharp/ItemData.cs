using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Item", order = 1)]
public class ItemData : UnlockableBase
{
	public bool inItemPool;

	public EItem eItem;

	public Texture icon;

	public EItemRarity rarity;

	public MyAchievement unlockRequirement;

	public int maxAmount;

	public int maxAmountPerRun;

	public int itemTickPriority;

	private ItemBase dummyItem;

	public override string GetName()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB8C8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override string GetDescription()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB8EE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public string GetShortDescription()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public ItemBase GetDummyItem()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB93E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB984) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB994) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB9A2) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBA0C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBA6A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type ItemData)}) and cannot be created as IL.");
	}

	public Color GetColor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBABB) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public override int CompareTo(UnlockableBase other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BBB11) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ItemData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BBBE0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

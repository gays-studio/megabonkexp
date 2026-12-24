using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.ShopItems;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Shop Item", order = 1)]
public class ShopItemData : UnlockableBase
{
	public EShopItem eShopItem;

	public Texture icon;

	public int maxLevel;

	public MyAchievement unlockRequirement;

	public bool canRefund;

	public float value;

	public int sortingOrder;

	[Header("Price Settings")]
	public int linearIncrease;

	public float exponentialMultiplier;

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BD864) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BD874) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BD882) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BD8D0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BD92A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type ShopItemData)}) and cannot be created as IL.");
	}

	private int GetLevelPrice(int level)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BD94D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override int GetPrice()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BDA84) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public int GetRefundPrice()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BDBC4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public int GetLevel()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BDAC1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool IsMaxLevel()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BDC05) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public new bool CanBuy()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BDE46) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public bool CanRefund()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BDF15) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetMaxLevel()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BDD69) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override int CompareTo(UnlockableBase other)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21BDF8C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public ShopItemData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BE090) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

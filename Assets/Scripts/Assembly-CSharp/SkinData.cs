using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Skin", order = 1)]
public class SkinData : UnlockableBase, IComparable<SkinData>
{
	public Texture icon;

	public Material[] materials;

	public ECharacter character;

	public MyAchievement unlockRequirement;

	public ESkinType skinType;

	public override string GetName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE0EA) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Localization.LocalizedReference, actually {'this' (function parameter, type SkinData)}) and cannot be created as IL.");
	}

	public override string GetDescription()
	{
		throw new AnalysisFailedException("No IL was generated.");
	}

	public override int GetPrice()
	{
		throw new AnalysisFailedException("An action of type AddRegToRegAction at (0x21BE177) is corrupt (Missing an argument) and cannot be created as IL.");
	}

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE294) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE2A4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BE2B2) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE31C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BE364) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public int CompareTo(SkinData other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BE3E8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

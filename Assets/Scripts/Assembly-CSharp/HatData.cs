using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.Hats;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Hat", order = 1)]
public class HatData : UnlockableBase
{
	[Header("Hat Data")]
	public EHat eHat;

	public Texture icon;

	public MyAchievement unlockRequirement;

	public bool useCharacterAltMesh;

	[Header("Hat Render")]
	public Mesh mesh;

	public Material material;

	public List<HatOrientation> orientations;

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB714) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB724) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB732) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB79C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB7D5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override int CompareTo(UnlockableBase other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB7FF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

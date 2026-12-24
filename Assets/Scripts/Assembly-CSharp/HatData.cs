using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.Hats;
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
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return unlockRequirement;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		return null;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "HAT", "Hat");
	}

	public override string GetInternalName()
	{
		return base.name + "_hat";
	}

	public override int CompareTo(UnlockableBase other)
	{
		int num = sortingPriority.CompareTo(other.sortingPriority);
		if (num != 0)
		{
			return num;
		}
		num = GetPrice().CompareTo(other.GetPrice());
		if (num != 0)
		{
			return num;
		}
		return string.Compare(GetName(), other.GetName(), StringComparison.Ordinal);
	}
}

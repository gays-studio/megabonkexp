using System;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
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
		if (localizedName.IsEmpty)
		{
			return "[MISSING LOCALIZATION]";
		}
		return localizedName.GetLocalizedString() + " " + LocalizationUtility.GetCharacterName(character);
	}

	public override string GetDescription()
	{
		return GetName();
	}

	public override int GetPrice()
	{
		return Mathf.RoundToInt((float)((int)skinType * 6) * 1.75f);
	}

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
		return LocalizationUtility.GetLocalizedString("Unlockables", "CHARACTER_COLOR", "Skin");
	}

	public override string GetInternalName()
	{
		return $"{base.name}{character}";
	}

	public int CompareTo(SkinData other)
	{
		if ((object)this == other)
		{
			return 0;
		}
		if ((object)other == null)
		{
			return 1;
		}
		if (character == other.character)
		{
			return skinType.CompareTo(other.skinType);
		}
		return character.CompareTo(other.character);
	}
}

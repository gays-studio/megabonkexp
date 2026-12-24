using System.Collections.Generic;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Character", order = 1)]
public class CharacterData : UnlockableBase
{
	[Header("Meta")]
	public ECharacter eCharacter;

	public Texture icon;

	[Header("Stats")]
	public List<StatModifier> statModifiers;

	[Header("Other")]
	public GameObject prefab;

	public AudioClip[] audioFootsteps;

	public MusicTrack themeSong;

	[Header("Data")]
	public WeaponData weapon;

	public PassiveData passive;

	public float colliderHeight = 3.85f;

	public float colliderWidth = 0.7f;

	public Dictionary<EStatCategory, float> categoryScores;

	public Dictionary<EStatCategory, float> categoryRatios;

	public List<StatCategoryRatio> StatCategoryRatios;

	[Header("Unlocks")]
	public MyAchievement achievementRequirement;

	public int numQuestsRequiredForVisibilityInCharacterSelection;

	[Header("Renderer")]
	public Mesh meshDefault;

	public Mesh meshLow;

	public Mesh meshLowest;

	public void Init()
	{
		categoryRatios = new Dictionary<EStatCategory, float>();
		foreach (StatCategoryRatio statCategoryRatio in StatCategoryRatios)
		{
			categoryRatios[statCategoryRatio.category] = statCategoryRatio.value;
		}
		if (passive != null)
		{
			passive.Init();
		}
	}

	public override Texture GetIcon()
	{
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return achievementRequirement;
	}

	public bool IsBlackedOutInCharacterSelectionScreen()
	{
		if (achievementRequirement != null && achievementRequirement.IsUnlocked())
		{
			return false;
		}
		return MyStats.GetStat(EMyStat.questsCompleted.ToString()) < (float)numQuestsRequiredForVisibilityInCharacterSelection;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		if (weapon.GetUnlockRequirement() == null)
		{
			return null;
		}
		return weapon;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "CHARACTER", "Character");
	}

	public override string GetInternalName()
	{
		return eCharacter.ToString();
	}

	public int GetDisplayRank()
	{
		return SaveManager.Instance.progression.GetCharacterProgression(eCharacter).GetRank();
	}
}

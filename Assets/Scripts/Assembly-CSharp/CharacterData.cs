using System.Collections.Generic;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Cpp2IlInjected;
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

	public float colliderHeight;

	public float colliderWidth;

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
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21BAEBA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB0D4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BB0E7) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public bool IsBlackedOutInCharacterSelectionScreen()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB154) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB254) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB2DC) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BB33A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type CharacterData)}) and cannot be created as IL.");
	}

	public int GetDisplayRank()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BB371) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

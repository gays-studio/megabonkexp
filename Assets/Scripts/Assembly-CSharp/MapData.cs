using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data.MapsAndStages;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Mapping/MapData", order = 1)]
public class MapData : UnlockableBase
{
	public StageData[] stages;

	[Header("Meta")]
	public EMap eMap;

	public Texture icon;

	public Texture mapIconBig;

	public EMapType mapType;

	[Header("Unlocks")]
	public MyAchievement achievementRequirement;

	public int unlockOrder;

	[Header("Map Generation")]
	public GameObject[] shrines;

	public RandomMapObject[] randomObjectsOverride;

	public float numShrinesMultiplier;

	public float numChestsMultiplier;

	public float numShrinesPotsAndOtherMultiplier;

	[Header("Enemy spawning")]
	public float stageDuration;

	[Header("Audio")]
	public AudioClip ambience;

	public MusicTrack[] musicTracks;

	public MusicTrack bossTrack;

	[Header("Other")]
	public bool isWaterDamaging;

	public Material finalStageMaterial;

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BBBF4) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BBC04) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BBC12) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBC7C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BBCDA) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type MapData)}) and cannot be created as IL.");
	}
}

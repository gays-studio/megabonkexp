using Assets.Scripts.Audio.Music;
using Assets.Scripts.Game.MapGeneration;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data.MapsAndStages;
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

	public float numShrinesMultiplier = 1f;

	public float numChestsMultiplier = 1f;

	public float numShrinesPotsAndOtherMultiplier = 1f;

	[Header("Enemy spawning")]
	public float stageDuration = 600f;

	[Header("Audio")]
	public AudioClip ambience;

	public MusicTrack[] musicTracks;

	public MusicTrack bossTrack;

	[Header("Other")]
	public bool isWaterDamaging;

	public Material finalStageMaterial;

	public override Texture GetIcon()
	{
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return achievementRequirement;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		return null;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "MAP", "Map");
	}

	public override string GetInternalName()
	{
		return eMap.ToString();
	}
}

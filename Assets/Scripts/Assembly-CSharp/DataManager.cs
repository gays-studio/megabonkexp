using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data.Hats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;
using UnityEngine;

public class DataManager : MonoBehaviour
{
	public List<ShopItemData> unsortedShopItems;

	public List<WeaponData> unsortedWeapons;

	public List<CharacterData> unsortedCharacterData;

	public List<TomeData> unsortedTomes;

	public List<MapData> maps;

	public List<EnemyData> unsortedEnemies;

	public List<EncounterData> unsortedEncounters;

	public List<MyAchievement> unsortedAchievements;

	public List<ItemData> unsortedItems;

	public List<UnlockableBase> unsortedUnlockables;

	public List<SkinData> unsortedSkins;

	public List<MusicTrack> unsortedMusic;

	public List<HatData> unsortedHats;

	private Dictionary<EWeapon, WeaponData> weapons;

	private Dictionary<ECharacter, CharacterData> characterData;

	private Dictionary<ETome, TomeData> tomeData;

	private Dictionary<EEnemy, EnemyData> enemyData;

	private Dictionary<EEncounter, EncounterData> encounterData;

	private Dictionary<EItem, ItemData> itemData;

	private Dictionary<string, MyAchievement> achievementsData;

	private Dictionary<ECharacter, List<SkinData>> skinData;

	private Dictionary<EHat, HatData> hatData;

	public static Action A_DataLoaded;

	public static DataManager Instance;

	public Dictionary<EShopItem, ShopItemData> shopItems
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x23354F7) is corrupt (Return value is missing) and cannot be created as IL.");
		}
	}

	public void Load()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2333D42) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public ShopItemData GetShopItemData(EShopItem item)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335542) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public WeaponData GetWeapon(EWeapon weapon)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335592) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public CharacterData GetCharacterData(ECharacter character)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23355E2) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public TomeData GetTome(ETome eTome)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335632) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public MapData GetMap(EMap map)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23356A6) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public List<TomeData> GetAllTomes()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23357F2) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public List<WeaponData> GetAllWeapons()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335852) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public EnemyData GetEnemyData(EEnemy eEnemy)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23358B8) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public EncounterData GetEncounter(EEncounter encounter)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335942) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public MyAchievement GetAchievement(string internalName)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x233599B) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public ItemData GetItem(EItem item)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335A22) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public List<UnlockableBase> GetAllPurchasable()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2335A76) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private string GetCharactersPath()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2335B18) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	private string GetTomePath()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2335B48) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.Il2CppString) and cannot be created as IL.");
	}

	private string GetDataPath()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2335B78) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
	}

	public List<SkinData> GetSkins(ECharacter character)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335BC2) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public SkinData GetSkin(ECharacter character, int savedIndex)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2335C34) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public HatData GetHat(EHat eHat)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2335D17) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DataManager()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2335E65) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

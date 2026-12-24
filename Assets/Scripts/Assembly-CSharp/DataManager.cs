using System;
using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Audio.Music;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts._Data.Hats;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts._Data.ShopItems;
using Assets.Scripts._Data.Tomes;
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

	private Dictionary<EWeapon, WeaponData> weapons = new Dictionary<EWeapon, WeaponData>();

	private Dictionary<ECharacter, CharacterData> characterData = new Dictionary<ECharacter, CharacterData>();

	private Dictionary<ETome, TomeData> tomeData = new Dictionary<ETome, TomeData>();

	private Dictionary<EEnemy, EnemyData> enemyData = new Dictionary<EEnemy, EnemyData>();

	private Dictionary<EEncounter, EncounterData> encounterData = new Dictionary<EEncounter, EncounterData>();

	private Dictionary<EItem, ItemData> itemData = new Dictionary<EItem, ItemData>();

	private Dictionary<string, MyAchievement> achievementsData = new Dictionary<string, MyAchievement>();

	private Dictionary<ECharacter, List<SkinData>> skinData = new Dictionary<ECharacter, List<SkinData>>();

	private Dictionary<EHat, HatData> hatData = new Dictionary<EHat, HatData>();

	public static Action A_DataLoaded;

	public static DataManager Instance;

	public Dictionary<EShopItem, ShopItemData> shopItems { get; } = new Dictionary<EShopItem, ShopItemData>();

	public void Load()
	{
		Instance = this;
		foreach (ShopItemData unsortedShopItem in unsortedShopItems)
		{
			shopItems.Add(unsortedShopItem.eShopItem, unsortedShopItem);
		}
		foreach (WeaponData unsortedWeapon in unsortedWeapons)
		{
			if (unsortedWeapon.isEnabled)
			{
				unsortedWeapon.Init();
				weapons.Add(unsortedWeapon.eWeapon, unsortedWeapon);
			}
		}
		foreach (CharacterData unsortedCharacterDatum in unsortedCharacterData)
		{
			if (unsortedCharacterDatum.isEnabled)
			{
				characterData.Add(unsortedCharacterDatum.eCharacter, unsortedCharacterDatum);
				unsortedCharacterDatum.Init();
			}
		}
		foreach (MapData item in maps.ToList())
		{
			if (!item.isEnabled)
			{
				maps.Remove(item);
			}
		}
		foreach (TomeData unsortedTome in unsortedTomes)
		{
			if (unsortedTome.isEnabled)
			{
				tomeData.Add(unsortedTome.eTome, unsortedTome);
			}
		}
		foreach (EnemyData unsortedEnemy in unsortedEnemies)
		{
			enemyData.Add(unsortedEnemy.enemyName, unsortedEnemy);
		}
		foreach (EncounterData unsortedEncounter in unsortedEncounters)
		{
			encounterData.Add(unsortedEncounter.encounterType, unsortedEncounter);
		}
		foreach (MyAchievement unsortedAchievement in unsortedAchievements)
		{
			if (unsortedAchievement.isEnabled)
			{
				achievementsData.Add(unsortedAchievement.internalName, unsortedAchievement);
			}
		}
		foreach (ItemData unsortedItem in unsortedItems)
		{
			if (unsortedItem.isEnabled)
			{
				itemData.Add(unsortedItem.eItem, unsortedItem);
				unsortedItem.GetDummyItem();
			}
		}
		foreach (UnlockableBase unsortedUnlockable in unsortedUnlockables)
		{
			MyAchievement unlockRequirement = unsortedUnlockable.GetUnlockRequirement();
			if (unlockRequirement != null && unlockRequirement.isEnabled)
			{
				unlockRequirement.SetUnlockable(unsortedUnlockable);
			}
		}
		foreach (SkinData unsortedSkin in unsortedSkins)
		{
			if (!skinData.ContainsKey(unsortedSkin.character))
			{
				skinData.Add(unsortedSkin.character, new List<SkinData>());
			}
			skinData[unsortedSkin.character].Add(unsortedSkin);
		}
		foreach (HatData unsortedHat in unsortedHats)
		{
			if (unsortedHat.isEnabled)
			{
				hatData.Add(unsortedHat.eHat, unsortedHat);
			}
		}
		A_DataLoaded?.Invoke();
	}

	public ShopItemData GetShopItemData(EShopItem item)
	{
		return shopItems[item];
	}

	public WeaponData GetWeapon(EWeapon weapon)
	{
		return weapons[weapon];
	}

	public CharacterData GetCharacterData(ECharacter character)
	{
		return characterData[character];
	}

	public TomeData GetTome(ETome eTome)
	{
		return tomeData[eTome];
	}

	public MapData GetMap(EMap map)
	{
		foreach (MapData map2 in maps)
		{
			if (map2.eMap == map)
			{
				return map2;
			}
		}
		return null;
	}

	public List<TomeData> GetAllTomes()
	{
		return tomeData.Values.ToList();
	}

	public List<WeaponData> GetAllWeapons()
	{
		return weapons.Values.ToList();
	}

	public EnemyData GetEnemyData(EEnemy eEnemy)
	{
		if (enemyData.ContainsKey(eEnemy))
		{
			return enemyData[eEnemy];
		}
		return null;
	}

	public EncounterData GetEncounter(EEncounter encounter)
	{
		return encounterData[encounter];
	}

	public MyAchievement GetAchievement(string internalName)
	{
		if (achievementsData.ContainsKey(internalName))
		{
			return achievementsData[internalName];
		}
		return null;
	}

	public ItemData GetItem(EItem item)
	{
		return itemData[item];
	}

	public List<UnlockableBase> GetAllPurchasable()
	{
		List<UnlockableBase> list = new List<UnlockableBase>();
		list.AddRange(unsortedCharacterData);
		list.AddRange(unsortedWeapons);
		list.AddRange(unsortedTomes);
		list.AddRange(unsortedItems);
		return list;
	}

	private string GetCharactersPath()
	{
		return "Assets/Scripts/_Data/Characters";
	}

	private string GetTomePath()
	{
		return "Assets/Scripts/_Data/Tomes";
	}

	private string GetDataPath()
	{
		return "Assets/Scripts/_Data";
	}

	public List<SkinData> GetSkins(ECharacter character)
	{
		return skinData[character];
	}

	public SkinData GetSkin(ECharacter character, int savedIndex)
	{
		if (savedIndex < 0 || skinData[character].Count <= savedIndex)
		{
			return GetSkins(character)[0];
		}
		return GetSkins(character)[savedIndex];
	}

	public HatData GetHat(EHat eHat)
	{
		if (eHat == EHat.None)
		{
			return null;
		}
		return hatData[eHat];
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts._Data;
using Assets.Scripts._Data.ShopItems;
using Inventory__Items__Pickups;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;

public class PlayerInventory
{
	public PlayerStatsNew playerStats;

	public CharacterData characterData;

	public ItemInventory itemInventory;

	public WeaponInventory weaponInventory;

	public PlayerXp playerXp;

	public PlayerStatusEffects statusEffects;

	public PlayerHealth playerHealth;

	public TomeInventory tomeInventory;

	public StatInventory statInventory;

	public PassiveAbility passiveAbility;

	public ActiveAbility activeAbility;

	public static int maxGoldPerFrame = 10000;

	public static int goldThisFrame;

	private bool hasHitGoldCap;

	public int banishes;

	public int refreshes;

	public int skips;

	public static Action<PlayerInventory, int> A_GoldChange;

	public bool pause;

	private int pendingXp;

	public int skipsUsed;

	public int refreshesUsed;

	public int banishesUsed;

	public float gold { get; private set; }

	public int goldInt { get; private set; }

	public PlayerInventory(CharacterData characterData, bool ignoreShopItems = false)
	{
		this.characterData = characterData;
		InitSkipRefreshBanish();
		playerXp = new PlayerXp();
		itemInventory = new ItemInventory();
		weaponInventory = new WeaponInventory();
		statusEffects = new PlayerStatusEffects();
		tomeInventory = new TomeInventory();
		statInventory = new StatInventory();
		playerStats = new PlayerStatsNew(this, ignoreShopItems);
		playerHealth = new PlayerHealth(playerStats);
		passiveAbility = PassiveAbilityFactory.CreatePassiveAbility(characterData.passive);
		passiveAbility.Init();
		ProjectileScythe.nextHitIsBig = false;
		activeAbility = ActiveAbilityFactory.CreateAbility(EAbiltiyActive.Dash);
		activeAbility?.Init();
		if (!ignoreShopItems)
		{
			weaponInventory.AddWeapon(characterData.weapon, null);
		}
	}

	public void PhysicsTick()
	{
		if (!pause)
		{
			weaponInventory.Tick();
			itemInventory.Tick();
			playerStats.Tick();
			statusEffects.Tick();
			playerHealth.Tick();
			statInventory.Tick();
			passiveAbility.Tick();
			activeAbility?.Tick();
		}
	}

	public void Update()
	{
		hasHitGoldCap = false;
		goldThisFrame = 0;
	}

	public void AddUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		if (upgradable.GetType() == typeof(TomeData))
		{
			tomeInventory.AddTome((TomeData)upgradable, upgradeOffer, rarity);
		}
		else
		{
			weaponInventory.AddWeapon((WeaponData)upgradable, upgradeOffer);
		}
	}

	public void ChangeGold(int amount)
	{
		if (hasHitGoldCap)
		{
			return;
		}
		float num = amount;
		if (amount > 0)
		{
			num = (float)amount * playerStats.GetStat(EStat.GoldIncreaseMultiplier);
		}
		if (num > 0f)
		{
			int num2 = Mathf.RoundToInt(num);
			if (goldThisFrame + num2 > maxGoldPerFrame)
			{
				hasHitGoldCap = true;
				num = Mathf.FloorToInt(maxGoldPerFrame - goldThisFrame);
			}
			goldThisFrame += Mathf.FloorToInt(num);
		}
		gold = Mathf.Min(int.MaxValue, gold + num);
		int num3 = goldInt;
		goldInt = Mathf.FloorToInt(gold);
		A_GoldChange?.Invoke(this, goldInt - num3);
	}

	public void AddXp(int amount)
	{
		if (!ChallengesTracker.HasChallengeModifier("no_xp") && !playerHealth.IsDead())
		{
			pendingXp += amount;
		}
	}

	public void LateUpdate()
	{
		if (pendingXp > 0)
		{
			playerXp.AddXp(pendingXp);
			pendingXp = 0;
		}
	}

	public void AddSilver(int amount)
	{
		if (!playerHealth.IsDead())
		{
			SaveManager.Instance.progression.AddSilver(amount);
		}
	}

	public void AddLevel()
	{
		int amount = XpUtility.XpToNextLevelTotal(MyPlayer.Instance.inventory.playerXp.xp);
		AddXp(amount);
	}

	public int GetCharacterLevel()
	{
		return playerXp.level;
	}

	public bool HasPassive(EPassive passive)
	{
		return passiveAbility.GetPassiveType() == passive;
	}

	private void InitSkipRefreshBanish()
	{
		if (SaveManager.Instance.config.cfGameSettings.pege_mode == 1)
		{
			skips = 0;
			banishes = 0;
			refreshes = 0;
			return;
		}
		ShopItemData shopItemData = DataManager.Instance.GetShopItemData(EShopItem.Refresh);
		ShopItemData shopItemData2 = DataManager.Instance.GetShopItemData(EShopItem.Skip);
		ShopItemData shopItemData3 = DataManager.Instance.GetShopItemData(EShopItem.Banish);
		int num = (int)MyStats.GetStat(EMyStat.runs.ToString());
		int num2 = ((num > 2) ? 1 : 0);
		int num3 = ((num > 5) ? 1 : 0);
		int num4 = ((num > 8) ? 1 : 0);
		refreshes = Mathf.Min(shopItemData.GetLevel(), shopItemData.GetMaxLevel()) + num3;
		skips = Mathf.Min(shopItemData2.GetLevel(), shopItemData2.GetMaxLevel()) + num2;
		banishes = Mathf.Min(shopItemData3.GetLevel(), shopItemData3.GetMaxLevel()) + num4;
		skipsUsed = 0;
		refreshesUsed = 0;
		banishesUsed = 0;
	}

	public void Cleanup()
	{
		itemInventory.Cleanup();
		weaponInventory.Cleanup();
		statusEffects.OnDestroy();
		playerStats.OnDestroy();
		playerHealth.OnDestroy();
		passiveAbility.Cleanup();
	}
}

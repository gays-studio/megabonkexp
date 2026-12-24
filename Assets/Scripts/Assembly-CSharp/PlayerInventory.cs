using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesActives;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts._Data;
using Cpp2IlInjected;
using Inventory__Items__Pickups.Xp_and_Levels;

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

	public static int maxGoldPerFrame;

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

	public float gold
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2318C25) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public int goldInt
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2318C43) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public PlayerInventory(CharacterData characterData, bool ignoreShopItems = false)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2318D1C) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void PhysicsTick()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319258) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Update()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2319330) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void AddUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23193C9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void ChangeGold(int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319503) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void AddXp(int amount)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2319954) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	public void LateUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x2319999) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void AddSilver(int amount)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23199F3) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.Inventory__Items__Pickups.PlayerHealth, actually {'this' (function parameter, type PlayerInventory)}) and cannot be created as IL.");
	}

	public void AddLevel()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319AC1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetCharacterLevel()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319B98) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public bool HasPassive(EPassive passive)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319BB8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void InitSkipRefreshBanish()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2318F7F) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Cleanup()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2319BEB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

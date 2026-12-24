using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts._Data;
using Cpp2IlInjected;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Weapon", order = 1)]
public class WeaponData : UnlockableBase, IUpgradable
{
	public EWeapon eWeapon;

	public Texture icon;

	public bool onlySpawnWhenCloseEnemies;

	public Dictionary<EStat, float> baseStats;

	public float damage;

	public float knockback;

	public float critChance;

	public EElement element;

	public int projectiles;

	public int projectileBounces;

	public float attackDuration;

	public float maxDuration;

	public float maxSizeMultiplier;

	public float effectDuration;

	public float projectileSpeed;

	[Header("New Quantity and cooldown")]
	public float endCooldown;

	public float burstTime;

	public float minBurstInterval;

	[Header("Behaviour")]
	public bool canBounce;

	public EAmplificationMode amplificationMode;

	public float procCoefficient;

	public bool useVision;

	public bool canMultiHit;

	public bool hasCrosshair;

	public float spawnProjectileRange;

	public bool isAura;

	public Vector3 spawnOffset;

	public GameObject attack;

	public UpgradeData upgradeData;

	[Header("Unlocks")]
	public MyAchievement AchievementRequirement;

	public string damageSourceName
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BEA17) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x21BEA27) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	public void Init()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BEAB3) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type WeaponData)}) and cannot be created as IL.");
	}

	public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BEC65) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override Texture GetIcon()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BEC94) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override MyAchievement GetUnlockRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BECA7) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BECB2) is corrupt (Return value has a type of System.Int32, expecting an object of type Assets.Scripts.Saves___Serialization.Progression.Achievements.UnlockableBase) and cannot be created as IL.");
	}

	public override string GetUnlockableTypeDisplayString()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BED1C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}

	public override string GetInternalName()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BED7A) is corrupt (Mismatched instance parameter. Expecting an instance of System.Enum, actually {'this' (function parameter, type WeaponData)}) and cannot be created as IL.");
	}

	public int GetLevel()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BEDCB) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type WeaponData)}) and cannot be created as IL.");
	}

	public int GetMaxLevel()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BEDF2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public List<StatModifier> GetUpgradeOffer(ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BEE0E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float GetBaseStat(EStat eStat)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BEE5F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
	}

	public float CalculateTotalDistance(float initialSpeed, float reduction)
	{
		return 0f;
	}

	public float GetSpawnProjectileRange()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x21BEEB8) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public override string ToString()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x21BEF7F) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}

	public WeaponData()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x21BF27E) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

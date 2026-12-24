using System.Collections.Generic;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Weapon", order = 1)]
public class WeaponData : UnlockableBase, IUpgradable
{
	public EWeapon eWeapon;

	public Texture icon;

	public bool onlySpawnWhenCloseEnemies;

	public Dictionary<EStat, float> baseStats;

	public float damage = 10f;

	public float knockback = 0.1f;

	public float critChance;

	public EElement element;

	public int projectiles = 1;

	public int projectileBounces;

	public float attackDuration = 1.5f;

	public float maxDuration = -1f;

	public float maxSizeMultiplier = -1f;

	public float effectDuration = 1.5f;

	public float projectileSpeed = 1f;

	[Header("New Quantity and cooldown")]
	public float endCooldown = 1f;

	public float burstTime = 0.5f;

	public float minBurstInterval = 0.1f;

	[Header("Behaviour")]
	public bool canBounce;

	public EAmplificationMode amplificationMode;

	public float procCoefficient = 1f;

	public bool useVision = true;

	public bool canMultiHit = true;

	public bool hasCrosshair;

	public float spawnProjectileRange = 50f;

	public bool isAura;

	public Vector3 spawnOffset = new Vector3(0f, 1f, 1f);

	public GameObject attack;

	public UpgradeData upgradeData;

	[Header("Unlocks")]
	public MyAchievement AchievementRequirement;

	public string damageSourceName { get; private set; }

	public void Init()
	{
		damageSourceName = eWeapon.ToString();
		baseStats = new Dictionary<EStat, float>();
		baseStats.Add(EStat.AttackSpeed, 1f);
		baseStats.Add(EStat.DamageMultiplier, damage);
		baseStats.Add(EStat.KnockbackMultiplier, knockback);
		baseStats.Add(EStat.Projectiles, projectiles);
		baseStats.Add(EStat.ProjectileBounces, projectileBounces);
		baseStats.Add(EStat.DurationMultiplier, attackDuration);
		baseStats.Add(EStat.ProjectileSpeedMultiplier, projectileSpeed);
		baseStats.Add(EStat.SizeMultiplier, 1f);
		baseStats.Add(EStat.CritChance, critChance);
		baseStats.Add(EStat.CritDamage, 0f);
	}

	public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		if (level == 0)
		{
			return GetDescription();
		}
		return StatUtility.GetUpgradeDescriptionWeapon(upgradeOffer, this);
	}

	public override Texture GetIcon()
	{
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return AchievementRequirement;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		return null;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "WEAPON", "Weapon");
	}

	public override string GetInternalName()
	{
		return eWeapon.ToString();
	}

	public int GetLevel()
	{
		return GameManager.Instance.GetPlayerInventory().weaponInventory.GetWeaponLevel(eWeapon);
	}

	public int GetMaxLevel()
	{
		return InventoryUtility.GetWeaponMaxLevel();
	}

	public List<StatModifier> GetUpgradeOffer(ERarity rarity)
	{
		return upgradeData.GetUpgradeOffer(rarity, eWeapon);
	}

	public float GetBaseStat(EStat eStat)
	{
		return baseStats[eStat];
	}

	public float CalculateTotalDistance(float initialSpeed, float reduction)
	{
		float num = 0f;
		while (initialSpeed > 0f)
		{
			num += initialSpeed;
			initialSpeed = Mathf.Clamp(initialSpeed - reduction, 0f, 99f);
		}
		return num;
	}

	public float GetSpawnProjectileRange()
	{
		return spawnProjectileRange;
	}

	public override string ToString()
	{
		return $"Cooldown: {burstTime}\n" + $"Damage: {damage}\n" + $"Knockback: {knockback}\n" + $"Crit Chance: {critChance}\n" + $"Element: {element}\n" + $"Projectile count: {projectiles}\n" + $"Bounces: {projectileBounces}\n" + $"Duration: {attackDuration}\n" + $"Projecttile Speed: {projectileSpeed}\n" + $"Proc Coeffcient: {procCoefficient}\n";
	}
}

using System;
using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons.Projectiles;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Weapons
{
	public static class WeaponUtility
	{
		public static Action<DamageContainer> A_CreateDamageContainerPreAttack;

		private static StatComponents itemModifier;

		private static DamageContainer weaponDc;

		private static DamageContainer otherDc;

		private static List<int> availableIndexes;

		public static DamageContainer GetDamageContainer(WeaponBase weaponBase, ProjectileBase projectile, Enemy enemy, Vector3 direction, float forceDamage = -1f)
		{
			weaponDc.Reuse(weaponBase.weaponData.procCoefficient, weaponBase.weaponData.damageSourceName);
			weaponDc.direction = VectorExtensions.XZVector(direction);
			weaponDc.enemy = enemy;
			weaponDc.element = weaponBase.weaponData.element;
			weaponDc.knockback = GetKnockback(weaponBase);
			weaponDc.canProcJoe = true;
			float dcCritMultiplier = GetDcCritMultiplier(GetCritChance(weaponBase), weaponDc);
			MyPlayer.Instance.inventory.itemInventory.PreAttack(weaponDc, itemModifier);
			float num = GetNewDamage(GetWeaponDamage(weaponBase, forceDamage), itemModifier);
			if (weaponDc.crit)
			{
				num *= GetCritDamageMultiplier(weaponBase) * dcCritMultiplier;
			}
			weaponDc.damage = num;
			if (weaponDc.isExecute)
			{
				DamageUtility.ApplyExecute(weaponDc);
			}
			return weaponDc;
		}

		public static DamageContainer GetDamageContainer(DamageContainer recycleDc, float baseDamage, float procCoefficient, string damageSourceName, Vector3 direction, Enemy enemy)
		{
			otherDc.Reuse(procCoefficient, damageSourceName);
			otherDc.direction = direction;
			otherDc.enemy = enemy;
			if (damageSourceName == PlayerHealth.thornsDamageSource)
			{
				otherDc.canProcJoe = true;
			}
			float dcCritMultiplier = GetDcCritMultiplier(GetCritChance(null), otherDc);
			MyPlayer.Instance.inventory.itemInventory.PreAttack(otherDc, itemModifier);
			float num = GetNewDamage(baseDamage, itemModifier);
			if (otherDc.crit)
			{
				num *= GetCritDamageMultiplier(null) * dcCritMultiplier;
			}
			otherDc.damage = num;
			if (otherDc.isExecute)
			{
				DamageUtility.ApplyExecute(otherDc);
			}
			return otherDc;
		}

		private static float GetWeaponDamage(WeaponBase weaponBase, float forceDamage)
		{
			if (Math.Abs(forceDamage + 1f) > 0.01f)
			{
				return forceDamage;
			}
			float num = weaponBase.GetValue(EStat.DamageMultiplier);
			if (weaponBase.weaponData.eWeapon == EWeapon.Aegis)
			{
				num += PlayerStats.GetStat(EStat.Thorns);
			}
			return num;
		}

		private static float GetNewDamage(float baseDamage, StatComponents itemModifierStatComponents)
		{
			if (itemModifierStatComponents.hasModifications)
			{
				return PlayerStats.GetStatComponents(EStat.DamageMultiplier).GetFinalValue(itemModifierStatComponents) * baseDamage;
			}
			return PlayerStats.GetStat(EStat.DamageMultiplier) * baseDamage;
		}

		public static float GetDamage(WeaponBase weaponBase)
		{
			float num = weaponBase.GetValue(EStat.DamageMultiplier);
			if (weaponBase.weaponData.eWeapon == EWeapon.Aegis)
			{
				num += PlayerStats.GetStat(EStat.Thorns);
			}
			return num * PlayerStats.GetStat(EStat.DamageMultiplier);
		}

		private static float GetDamage(float damage)
		{
			return damage * PlayerStats.GetStat(EStat.DamageMultiplier);
		}

		private static float GetDcCritMultiplier(float critChance, DamageContainer dc)
		{
			if (!DamageUtility.GetCritDamageMultiplier(critChance, out float multiplier))
			{
				return 1f;
			}
			dc.crit = true;
			return multiplier;
		}

		public static float GetAttackSizeMultiplier(WeaponBase weaponBase)
		{
			float num = weaponBase.GetValue(EStat.SizeMultiplier) * PlayerStats.GetStat(EStat.SizeMultiplier);
			if (weaponBase.weaponData.maxSizeMultiplier > 1f)
			{
				num = Mathf.Min(num, weaponBase.weaponData.maxSizeMultiplier);
			}
			return num;
		}

		public static int GetAttackQuantity(WeaponBase weaponBase)
		{
			if (weaponBase.weaponData.eWeapon == EWeapon.Shotgun)
			{
				return 2;
			}
			int num = (int)PlayerStats.GetStat(EStat.Projectiles);
			return (int)Mathf.Max(weaponBase.GetValue(EStat.Projectiles) + (float)num, 1f);
		}

		public static int GetProjectileBounces(WeaponBase weaponBase)
		{
			return (int)weaponBase.GetValue(EStat.ProjectileBounces) + (int)PlayerStats.GetStat(EStat.ProjectileBounces);
		}

		public static float GetProjectileSpeed(WeaponBase weaponBase)
		{
			return weaponBase.GetValue(EStat.ProjectileSpeedMultiplier) * PlayerStats.GetStat(EStat.ProjectileSpeedMultiplier);
		}

		public static float GetDuration(WeaponBase weaponBase)
		{
			float num = weaponBase.GetValue(EStat.DurationMultiplier) * PlayerStats.GetStat(EStat.DurationMultiplier);
			if (weaponBase.weaponData.maxDuration > 0f)
			{
				num = Mathf.Min(num, weaponBase.weaponData.maxDuration);
			}
			return num;
		}

		public static float GetBurstInterval(WeaponBase weaponBase)
		{
			if (weaponBase.weaponData.burstTime <= 0f)
			{
				return 0f;
			}
			int attackQuantity = GetAttackQuantity(weaponBase);
			float stat = PlayerStats.GetStat(EStat.AttackSpeed);
			float a = weaponBase.weaponData.burstTime / (float)attackQuantity / stat;
			float b = Mathf.Max(weaponBase.weaponData.minBurstInterval / stat, Time.fixedDeltaTime);
			return Mathf.Max(Mathf.Max(a, b), Time.fixedDeltaTime);
		}

		public static float GetWeaponCooldown(WeaponBase weaponBase)
		{
			float endCooldown = weaponBase.weaponData.endCooldown;
			float num = weaponBase.GetValue(EStat.AttackSpeed) * PlayerStats.GetStat(EStat.AttackSpeed);
			float num2 = (float)GetAttackQuantity(weaponBase) * GetBurstInterval(weaponBase);
			return Mathf.Max(endCooldown / num + num2, Time.fixedDeltaTime);
		}

		public static float GetCritChance(WeaponBase weaponBase)
		{
			float num = PlayerStats.GetStat(EStat.CritChance);
			if (weaponBase != null)
			{
				num += weaponBase.GetValue(EStat.CritChance);
			}
			return num;
		}

		public static float GetCritDamageMultiplier(WeaponBase weaponBase)
		{
			float num = PlayerStats.GetStat(EStat.CritDamage);
			if (weaponBase != null)
			{
				num += weaponBase.GetValue(EStat.CritDamage);
			}
			return num;
		}

		public static float GetKnockback(WeaponBase weaponBase)
		{
			return weaponBase.GetValue(EStat.KnockbackMultiplier) * PlayerStats.GetStat(EStat.KnockbackMultiplier);
		}

		public static float GetDamageProjectile(ProjectileBase projectile)
		{
			float num = projectile.weaponBase.GetValue(EStat.DamageMultiplier) * PlayerStats.GetStat(EStat.DamageMultiplier);
			for (int i = 0; i < projectile.bounces; i++)
			{
				num = Mathf.Max(num, 1f);
			}
			return num;
		}

		public static float GetWeaponRange(WeaponBase weaponBase)
		{
			float num = (FinalFightController.isFightingFinalBoss ? 1.33f : 1f);
			return weaponBase.weaponData.spawnProjectileRange * num;
		}

		public static int GetMaxProjectilesPoolSize(EWeapon weapon)
		{
			return 250;
		}

		public static int GetMaxProjectileHitsPoolSize(EWeapon weapon)
		{
			return 10;
		}

		public static int GetMaxProjectileDonePoolSize(EWeapon weapon)
		{
			return 10;
		}

		public static int GetMaxAttacksPoolSize(EWeapon weapon)
		{
			return 100;
		}

		public static void WeaponAttack(WeaponBase weapon)
		{
			if (weapon.weaponData.isAura)
			{
				return;
			}
			Assets.Scripts.Inventory__Items__Pickups.Weapons.Attacks.WeaponAttack attack = PoolManager.Instance.GetAttack(weapon);
			if (attack != null)
			{
				attack.gameObject.SetActive(true);
				attack.transform.position = MyPlayer.Instance.transform.position + weapon.weaponData.spawnOffset;
				attack.SetAttack(weapon, MyPlayer.Instance);
			}
		}

		public static void LightningStrike(Enemy enemy, int bounces, DamageContainer dc, float bounceRange, float bounceProcCoefficient)
		{
			GameObject gameObject = PoolManager.Instance.lightningStrikePool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.25f;
			}
			enemy.DamageFromPlayerWeapon(dc);
			if (bounces > 0)
			{
				ChainLightning(enemy, bounces, bounceRange, dc, bounceProcCoefficient);
			}
		}

		private static void ChainLightning(Enemy initialEnemy, int numBounces, float bounceRange, DamageContainer sourceDc, float bounceProcCoefficient)
		{
			float damage = sourceDc.damage;
			Vector3 vector = initialEnemy.GetCenterPosition();
			HashSet<GameObject> hashSet = new HashSet<GameObject>();
			hashSet.Add(initialEnemy.gameObject);
			List<Vector3> list = new List<Vector3>();
			list.Add(vector);
			float damage2 = damage * 0.5f;
			for (int i = 0; i < numBounces; i++)
			{
				int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(null, vector, bounceRange, out Collider[] buffer);
				if (enemiesInRadiusSafe <= 0)
				{
					break;
				}
				List<int> list2 = new List<int>();
				for (int j = 0; j < enemiesInRadiusSafe; j++)
				{
					if (!hashSet.Contains(buffer[j].gameObject))
					{
						list2.Add(j);
					}
				}
				if (list2.Count <= 0)
				{
					break;
				}
				int index = UnityEngine.Random.Range(0, list2.Count);
				EnemyManager.Instance.GetEnemy(buffer[list2[index]], out Enemy enemy);
				vector = enemy.GetCenterPosition();
				DamageContainer damageContainer = new DamageContainer(bounceProcCoefficient, sourceDc.damageSource);
				damageContainer.damage = damage2;
				damageContainer.enemy = enemy;
				damageContainer.element = EElement.Lightning;
				enemy.DamageFromPlayerOther(damageContainer);
				hashSet.Add(enemy.gameObject);
				list.Add(vector);
			}
			if (list.Count >= 2)
			{
				GameObject gameObject = PoolManager.Instance.chainLightningPool.Get();
				if (gameObject != null)
				{
					gameObject.GetComponent<global::ChainLightning>().Set(list);
				}
			}
		}

		static WeaponUtility()
		{
			itemModifier = new StatComponents();
			weaponDc = new DamageContainer(0f, "");
			otherDc = new DamageContainer(0f, "");
			availableIndexes = new List<int>();
		}
	}
}

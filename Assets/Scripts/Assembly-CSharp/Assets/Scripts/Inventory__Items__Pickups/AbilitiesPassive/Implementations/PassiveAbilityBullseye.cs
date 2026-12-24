using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Extra;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityBullseye : PassiveAbility
	{
		private float critDamagePerLevel;

		public const int MAX_MARKERS = 20;

		private float markDuration;

		private float markCooldown;

		private float markReadyAtTime;

		private float explosionRadius;

		private float maxExplosionRadius;

		private float explosionDamage;

		private static float minCooldown;

		private static float maxCooldown;

		private float cooldownReductionPerLevel;

		private static Dictionary<Enemy, float> markedEnemies;

		public static string damageSource;

		private DamageContainer reuseDc;

		private bool isExplosionDamage;

		public override void Init()
		{
			Reset();
			GameManager.A_StageStarted += OnStageStarted;
			Enemy.A_Damage += OnEnemyDamaged;
			Enemy.A_EnemySpawned += OnEnemySpawned;
			Enemy.A_EnemyReleasedFromPool += OnEnemyReleasedFromPool;
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Cleanup()
		{
			GameManager.A_StageStarted -= OnStageStarted;
			Enemy.A_Damage -= OnEnemyDamaged;
			Enemy.A_EnemySpawned -= OnEnemySpawned;
			Enemy.A_EnemyReleasedFromPool -= OnEnemyReleasedFromPool;
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		private void OnLevelup(int level)
		{
			markCooldown = Mathf.Clamp(maxCooldown - cooldownReductionPerLevel * (float)level, minCooldown, maxCooldown);
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * critDamagePerLevel,
				stat = EStat.CritDamage,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		private void OnStageStarted()
		{
			Reset();
		}

		private void OnEnemySpawned(Enemy enemy)
		{
			if (markedEnemies == null || MyTime.time < markReadyAtTime)
			{
				return;
			}
			GameObject gameObject = PoolManager.Instance.bullseyePool.Get();
			if (!(gameObject == null))
			{
				markedEnemies.Add(enemy, MyTime.time + markDuration);
				markReadyAtTime = MyTime.time + markCooldown;
				gameObject.GetComponent<BullseyeMarker>().Set(enemy, markDuration);
			}
		}

		private void OnEnemyDamaged(Enemy enemy, DamageContainer dc)
		{
			if (dc == null || enemy == null || dc.enemy == null || isExplosionDamage || !markedEnemies.ContainsKey(enemy) || !(markedEnemies[enemy] > MyTime.time))
			{
				return;
			}
			markedEnemies.Remove(enemy);
			float num = Mathf.Min((1f + (PlayerStats.GetStat(EStat.SizeMultiplier) - 1f) * 0.5f) * explosionRadius, maxExplosionRadius);
			isExplosionDamage = true;
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, dc.enemy.GetCenterPosition(), num, out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy2))
				{
					reuseDc.Reuse(0f, damageSource);
					reuseDc.damage = explosionDamage * dc.damage;
					reuseDc.enemy = enemy2;
					enemy2.DamageFromPlayerOther(reuseDc);
				}
			}
			isExplosionDamage = false;
			GameObject gameObject = PoolManager.Instance.explosionPool.Get();
			if (gameObject != null)
			{
				gameObject.SetActive(true);
				gameObject.transform.position = dc.enemy.GetCenterPosition() + VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere) * 0.4f;
				gameObject.transform.localScale = Vector3.one * num;
			}
			AudioManager.Instance.Bullseye();
		}

		private void OnEnemyReleasedFromPool(Enemy enemy)
		{
			if (markedEnemies != null && markedEnemies.ContainsKey(enemy))
			{
				markedEnemies.Remove(enemy);
			}
		}

		private void Reset()
		{
			markedEnemies = new Dictionary<Enemy, float>();
			markReadyAtTime = MyTime.time + markCooldown;
		}

		public static bool IsMarkedEnemy(Enemy enemy)
		{
			if (markedEnemies == null)
			{
				return false;
			}
			if (markedEnemies.Count > 0 && markedEnemies.ContainsKey(enemy))
			{
				return markedEnemies[enemy] > MyTime.time;
			}
			return false;
		}

		public override void Tick()
		{
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Bullseye;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.CritDamage) ?? "");
			dictionary.Add("value1", $"{critDamagePerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityBullseye()
		{
			critDamagePerLevel = 0.01f;
			markDuration = 30f;
			markCooldown = 5f;
			explosionRadius = 10f;
			maxExplosionRadius = 40f;
			explosionDamage = 1f;
			cooldownReductionPerLevel = 0.04f;
			reuseDc = new DamageContainer(0f, EWeapon.Sniper.ToString());
		}

		static PassiveAbilityBullseye()
		{
			minCooldown = 0.75f;
			maxCooldown = 5f;
			damageSource = "Bullseye";
		}
	}
}

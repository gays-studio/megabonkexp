using System.Collections.Generic;
using Assets.Scripts.Actors;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Objects.Pooling;
using Inventory__Items__Pickups.Xp_and_Levels;
using UnityEngine;
using UnityEngine.Localization;

namespace Assets.Scripts.Inventory__Items__Pickups.AbilitiesPassive.Implementations
{
	public class PassiveAbilityPlague : PassiveAbility
	{
		private int levelsPerStack;

		private float radius;

		private float maxRadius;

		private float radiusPerLevel;

		private float duration;

		private float poisonDamagePerLevel;

		public override void Init()
		{
			Enemy.A_EnemyDied += OnEnemyDied;
			PlayerXp.A_LevelUp += OnLevelup;
		}

		public override void Cleanup()
		{
			Enemy.A_EnemyDied -= OnEnemyDied;
			PlayerXp.A_LevelUp -= OnLevelup;
		}

		private void OnEnemyDied(Enemy enemy, DamageContainer deathSource)
		{
			if (!enemy.debuffs.ContainsKey(EDebuff.Poison))
			{
				return;
			}
			int stacks = 1 + Mathf.FloorToInt((float)MyPlayer.Instance.inventory.GetCharacterLevel() / (float)levelsPerStack);
			int enemiesInRadiusSafe = EnemyTargeting.GetEnemiesInRadiusSafe(this, enemy.GetCenterPosition(), radius * PlayerStats.GetStat(EStat.SizeMultiplier), out var buffer);
			for (int i = 0; i < enemiesInRadiusSafe; i++)
			{
				if (EnemyManager.Instance.GetEnemy(buffer[i], out var enemy2))
				{
					enemy2.AddDebuff(EDebuff.Poison, null, duration, stacks);
				}
			}
			GameObject gameObject = PoolManager.Instance.poisonPool.Get();
			if (gameObject != null)
			{
				gameObject.transform.position = enemy.GetCenterPosition();
				gameObject.transform.localScale = Vector3.one * 2f * PlayerStats.GetStat(EStat.SizeMultiplier);
			}
		}

		public override void Tick()
		{
		}

		private void OnLevelup(int level)
		{
			StatModifier statModifier = new StatModifier
			{
				modification = (float)level * poisonDamagePerLevel,
				stat = EStat.PoisonDamageMultiplier,
				modifyType = EStatModifyType.Flat
			};
			SetStat(statModifier);
		}

		public override EPassive GetPassiveType()
		{
			return EPassive.Plague;
		}

		public override string GetDescription(LocalizedString localizedString)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("stat1", EnumUtility.EnumToReadable(EStat.PoisonDamageMultiplier) ?? "");
			dictionary.Add("value1", $"{poisonDamagePerLevel * 100f}%");
			return localizedString.GetLocalizedString(dictionary);
		}

		public PassiveAbilityPlague()
		{
			levelsPerStack = 5;
			radius = 4f;
			maxRadius = 12f;
			radiusPerLevel = 0.05f;
			duration = 4f;
			poisonDamagePerLevel = 0.01f;
		}
	}
}

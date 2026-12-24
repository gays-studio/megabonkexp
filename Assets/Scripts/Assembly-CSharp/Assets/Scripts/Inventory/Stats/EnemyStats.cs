using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory.Stats
{
	public static class EnemyStats
	{
		private static float overrideMaxSpeedAtTime;

		private static float maxSpeedMultiplier;

		private static float maxSpeedMultiplierOverride;

		private static int maxStunsAndFreezes;

		private static float startStunImmunityAtTime;

		private static float decreaseCcImmunityOverTime;

		private static int lastFoundCcCap;

		private static float lastFoundCcCapTime;

		private static float startPenetrationAtTime;

		private static float penetrationPerMinute;

		public static float GetHp(Enemy enemy)
		{
			EEnemy enemyName = enemy.enemyData.enemyName;
			int hp;
			if (enemyName == EEnemy.FrogGreen || enemyName == EEnemy.FrogBlue || enemyName == EEnemy.FrogRed)
			{
				hp = 500 + 20 * MyPlayer.Instance.inventory.GetCharacterLevel();
			}
			else if (enemyName == EEnemy.GoldenSkeleton || enemyName == EEnemy.XpSkeleton)
			{
				hp = 30 + MyPlayer.Instance.inventory.GetCharacterLevel();
			}
			else
			{
				hp = enemy.enemyData.hp;
			}
			if (enemy.enemyData.enemyName == EEnemy.GhostInvincible)
			{
				return float.MaxValue;
			}
			float enemyHp = MapController.runConfig.GetEnemyHp(hp);
			float stat = PlayerStats.GetStat(EStat.EnemyHpMultiplier);
			float num = 1f + CombatScaling.GetHpMultiplierAddition(out _, out _, out _) + PlayerStats.GetStat(EStat.Difficulty) * 1.1f;
			if (enemy.IsEliteChallenge())
			{
				num *= 15f;
			}
			else if (enemy.IsElite())
			{
				num *= 10f;
			}
			else if (enemy.IsChallenge())
			{
				num *= 7f;
			}
			if (enemy.IsBoss())
			{
				int stageIndex = MapController.GetStageIndex();
				if (stageIndex == 2)
				{
					num *= 5f;
				}
				else if (stageIndex == 1)
				{
					num *= 2.5f;
				}
			}
			float num2 = enemyHp * num * stat;
			if (float.IsInfinity(num2) || float.IsNaN(num2))
			{
				return float.MaxValue;
			}
			return Mathf.Max(0f, num2);
		}

		public static float GetSpeed(EnemyData enemyData)
		{
			if (enemyData.enemyName == EEnemy.GhostKing)
			{
				return enemyData.speed;
			}
			float enemySpeed = MapController.runConfig.GetEnemySpeed(enemyData.speed);
			float stat = PlayerStats.GetStat(EStat.EnemySpeedMultiplier);
			float num = 1f + CombatScaling.GetSpeedMultiplierAddition(out _, out _, out _) + PlayerStats.GetStat(EStat.Difficulty) * 0.5f;
			if (GameManager.Instance.isCrypt)
			{
				num += GetParkourMultiplier();
			}
			return Mathf.Clamp(enemySpeed * num * stat, 0f, GetMaxSpeed());
		}

		private static float GetMaxSpeed()
		{
			if (MyTime.finalSwarmTimer < overrideMaxSpeedAtTime)
			{
				return maxSpeedMultiplier;
			}
			float num = (MyTime.finalSwarmTimer - overrideMaxSpeedAtTime) / 60f * 6f;
			return Mathf.Min(maxSpeedMultiplier + num, maxSpeedMultiplierOverride);
		}

		public static float GetDamage(Enemy enemy)
		{
			float enemyDamage = MapController.runConfig.GetEnemyDamage(enemy.enemyData.damage);
			float stat = PlayerStats.GetStat(EStat.EnemyDamageMultiplier);
			float num = 1f + CombatScaling.GetDamageMultiplierAddition(out _, out _, out _) + PlayerStats.GetStat(EStat.Difficulty);
			if (enemy.IsElite())
			{
				num *= 1.5f;
			}
			return Mathf.Clamp(enemyDamage * num * stat, 0f, float.MaxValue);
		}

		public static float GetEliteChance(EnemyData enemyData)
		{
			if (!enemyData.canBeElite)
			{
				return 0f;
			}
			return PlayerStats.GetStat(EStat.EliteSpawnIncrease) * 0.006f;
		}

		public static float GetKnockbackResistance(Enemy enemy)
		{
			float knockbackResistance = enemy.enemyData.knockbackResistance;
			float extraKnockback = enemy.GetExtraKnockback();
			float num = 1f + CombatScaling.GetKnockbackResistanceMultiplierAddition(out _, out _, out _) + PlayerStats.GetStat(EStat.Difficulty);
			if (enemy.IsElite())
			{
				num *= 1.5f;
			}
			return (1f + knockbackResistance + extraKnockback) * num;
		}

		public static int GetCapCC()
		{
			if (MyTime.time <= lastFoundCcCapTime)
			{
				return lastFoundCcCap;
			}
			lastFoundCcCapTime = MyTime.time;
			if (MyTime.finalSwarmTimer < startStunImmunityAtTime)
			{
				return maxStunsAndFreezes;
			}
			float num = (MyTime.finalSwarmTimer - startStunImmunityAtTime) / decreaseCcImmunityOverTime;
			int num2 = maxStunsAndFreezes - (int)((float)maxStunsAndFreezes * num);
			if (num2 < 0)
			{
				num2 = 0;
			}
			lastFoundCcCap = num2;
			return num2;
		}

		public static float GetEvasionAndArmorPenetration()
		{
			if (MyTime.finalSwarmTimer < startPenetrationAtTime)
			{
				return 0f;
			}
			return (float)Mathf.FloorToInt((MyTime.finalSwarmTimer - startPenetrationAtTime) / 60f) * penetrationPerMinute;
		}

		private static float GetParkourMultiplier()
		{
			float num = MyTime.cryptTimer - GameManager.Instance.dungeonTimeToComplete;
			if (num <= 0f)
			{
				return 0f;
			}
			return num * 0.2f;
		}

		static EnemyStats()
		{
			overrideMaxSpeedAtTime = 720f;
			maxSpeedMultiplier = 90f;
			maxSpeedMultiplierOverride = 250f;
			maxStunsAndFreezes = 15;
			startStunImmunityAtTime = 1200f;
			decreaseCcImmunityOverTime = 1800f;
			lastFoundCcCap = 15;
			startPenetrationAtTime = 3600f;
			penetrationPerMinute = 0.0002f;
		}
	}
}

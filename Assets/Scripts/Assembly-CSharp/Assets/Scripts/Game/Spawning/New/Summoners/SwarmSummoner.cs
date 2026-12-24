using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class SwarmSummoner : BaseSummoner
	{
		private List<EEnemy> finalSwarmEnemies = new List<EEnemy> { EEnemy.Ghost };

		public const float swarmSummonInterval = 0.5f;

		private int ghostTier;

		private bool hasSwappedEnemy;

		private List<Enemy> spawnedEnemies = new List<Enemy>();

		private float swarmHpMultiplier = 1.3f;

		private float swarmSpeedMultiplier = 1.2f;

		protected override void Init()
		{
		}

		protected override void TickExtra()
		{
			if (!hasSwappedEnemy)
			{
				if (MyTime.finalSwarmTimer > 60f && ghostTier == 0)
				{
					GenerateCardsForSummoner(new List<EEnemy> { EEnemy.GreaterGhost });
					ghostTier = 1;
				}
				if (MyTime.finalSwarmTimer > 360f && ghostTier == 1)
				{
					GenerateCardsForSummoner(new List<EEnemy> { EEnemy.GhostPurple });
					ghostTier = 2;
				}
				if (MyTime.finalSwarmTimer > 720f && ghostTier == 2)
				{
					GenerateCardsForSummoner(new List<EEnemy> { EEnemy.GhostRed });
					ghostTier = 3;
				}
			}
		}

		protected override List<EEnemy> GetEnemies()
		{
			if (GameManager.Instance.IsFinalSwarm())
			{
				return finalSwarmEnemies;
			}
			return currentEnemies;
		}

		public override float GetSummonInterval()
		{
			return swarmSummonInterval;
		}

		public override float GetBaseCreditsPerSecond()
		{
			float num = 0f;
			foreach (EEnemy currentEnemy in currentEnemies)
			{
				num += DataManager.Instance.GetEnemyData(currentEnemy).creditCost;
			}
			float num2 = num / (float)currentEnemies.Count;
			return (float)GetNumTargetEnemies() * num2 * 0.05f;
		}

		public override float GetInitialCredits()
		{
			return 0f;
		}

		public override int GetNumTargetEnemies()
		{
			if (GameManager.Instance.IsFinalSwarm())
			{
				float num = Mathf.Clamp(MyTime.finalSwarmTimer * 2.5f, 0f, EnemyManager.Instance.GetNumMaxEnemies()) + 50f;
				return Mathf.RoundToInt(GetMultiplier() * num);
			}
			int stageIndex = MapController.GetStageIndex();
			float stat = PlayerStats.GetStat(EStat.Difficulty);
			return Mathf.RoundToInt((float)(240 + 65 * stageIndex) * (1f + stat));
		}

		protected override bool UseDirectionBias()
		{
			return true;
		}

		public override List<Enemy> SpendCredits(bool useWeights = true)
		{
			spawnedEnemies.Clear();
			if (EnemyManager.Instance.HasMaxEnemies())
			{
				return spawnedEnemies;
			}
			int num = 0;
			while (credits > 0f && enemiesThisSecond < 500)
			{
				EnemyCard randomCard = GetRandomCard(useWeights);
				if (randomCard == null)
				{
					break;
				}
				credits -= randomCard.cost;
				EEnemyFlag flag = randomCard.isElite ? EEnemyFlag.Elite : EEnemyFlag.None;
				Enemy enemy = EnemyManager.Instance.SpawnEnemy(randomCard.enemy, id, forceSpawn: false, flag, UseDirectionBias());
				if (enemy == null)
				{
					break;
				}
				enemy.SetSpeedMultiplier(swarmSpeedMultiplier);
				enemy.SetSwarmMultiplierHp(swarmHpMultiplier);
				spawnedEnemies.Add(enemy);
				enemiesThisSecond++;
				num++;
				if (num >= 200)
				{
					break;
				}
			}
			return spawnedEnemies;
		}

		protected override bool ForceSpawn()
		{
			return false;
		}

		public SwarmSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
		}
	}
}

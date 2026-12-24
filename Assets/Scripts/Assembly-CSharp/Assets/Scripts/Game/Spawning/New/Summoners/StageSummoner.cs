using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class StageSummoner : BaseSummoner
	{
		private List<EEnemy> enemyPool = new List<EEnemy>();

		private float capReduction = 0.25f;

		public bool AddEnemyToPoolAndPickNewCard(List<EEnemy> eEnemy, out EEnemy selectedEnemy)
		{
			selectedEnemy = EEnemy.Skeleton;
			if (enemyPool.Count <= 0)
			{
				return false;
			}
			float num = GetCreditsPerSecond() * GetSummonInterval();
			List<EEnemy> list = new List<EEnemy>();
			foreach (EEnemy item in enemyPool)
			{
				EnemyData enemyData = DataManager.Instance.GetEnemyData(item);
				if (num >= enemyData.creditCost && MyTime.stageTimer > enemyData.canSpawnAfterTime)
				{
					list.Add(item);
				}
			}
			if (list.Count <= 0)
			{
				return false;
			}
			selectedEnemy = list[UnityEngine.Random.Range(0, list.Count)];
			enemyPool.Remove(selectedEnemy);
			currentEnemies.Add(selectedEnemy);
			GenerateCardsForSummoner(GetEnemies());
			return true;
		}

		protected override void Init()
		{
		}

		protected override List<EEnemy> GetEnemies()
		{
			return currentEnemies;
		}

		public override float GetSummonInterval()
		{
			float num = 1f - PlayerStats.GetStat(EStat.Difficulty) * 0.5f;
			return Mathf.Clamp(num, 0.1f, 2f) * 2f;
		}

		public float GetBaseCreditsPerSecondUncapped()
		{
			float num = MyTime.stageTimer / 60f;
			return (1f + num * 0.5f) * PlayerStats.GetStat(EStat.EnemyAmountMultiplier);
		}

		public override float GetBaseCreditsPerSecond()
		{
			if (!IsGainingCredits())
			{
				return 0f;
			}
			float baseCreditsPerSecondUncapped = GetBaseCreditsPerSecondUncapped();
			if (IsTargetEnemiesReached())
			{
				return baseCreditsPerSecondUncapped * capReduction;
			}
			return baseCreditsPerSecondUncapped;
		}

		public override float GetInitialCredits()
		{
			return 0f;
		}

		public override int GetNumTargetEnemies()
		{
			float num = Mathf.Lerp(5f, 205f, MyTime.stageTimer / MapController.currentMap.stageDuration);
			float stat = PlayerStats.GetStat(EStat.EnemyAmountMultiplier);
			return Mathf.RoundToInt(GetMultiplier() * num * stat);
		}

		protected override bool UseDirectionBias()
		{
			if (GameManager.Instance != null)
			{
				return !GameManager.Instance.isCrypt;
			}
			return true;
		}

		protected override bool ForceSpawn()
		{
			return false;
		}

		private bool IsGainingCredits()
		{
			if (MapController.currentMap.eMap != EMap.Graveyard)
			{
				return true;
			}
			if (GameManager.Instance.isCrypt && !GameManager.Instance.isDungeonTimerStarted)
			{
				return false;
			}
			if (RsgController.Instance != null && RsgController.Instance.roomBoss.isFightingBoss)
			{
				return false;
			}
			if (GameManager.Instance.isCrypt)
			{
				if (GameManager.Instance.isDungeonOvertime)
				{
					return false;
				}
				if (ChallengesTracker.HasChallengeModifier("crypt"))
				{
					return false;
				}
			}
			return true;
		}

		private bool IsTargetEnemiesReached()
		{
			return EnemyManager.Instance.GetEnemiesFromSummoner(id) >= GetNumTargetEnemies();
		}

		public StageSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			int stageIndex = MapController.GetStageIndex();
			EMap eMap = MapController.currentMap.eMap;
			List<EEnemy> list = new List<EEnemy>();
			foreach (EnemyData unsortedEnemy in DataManager.Instance.unsortedEnemies)
			{
				if ((unsortedEnemy.maps & eMap) == eMap && unsortedEnemy.minStage <= stageIndex)
				{
					list.Add(unsortedEnemy.enemyName);
				}
			}
			enemyPool.AddRange(list);
			foreach (EEnemy defaultEnemy in defaultEnemies)
			{
				if (enemyPool.Contains(defaultEnemy))
				{
					enemyPool.Remove(defaultEnemy);
				}
			}
		}
	}
}

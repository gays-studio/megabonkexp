using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class ChallengeSummoner : BaseSummoner
	{
		private List<EEnemy> enemyPool = new List<EEnemy>();

		private Vector3 pos;

		public ChallengeSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
		}

		protected override void Init()
		{
			enemyPool = new List<EEnemy>();
			int stageIndex = MapController.GetStageIndex();
			EMap eMap = MapController.currentMap.eMap;
			float num = GetInitialCredits() * 0.5f;
			List<EEnemy> list = new List<EEnemy>();
			foreach (EnemyData unsortedEnemy in DataManager.Instance.unsortedEnemies)
			{
				if ((unsortedEnemy.maps & eMap) == eMap && unsortedEnemy.minStage <= stageIndex && unsortedEnemy.creditCost <= num)
				{
					list.Add(unsortedEnemy.enemyName);
				}
			}
			enemyPool.Add(list[UnityEngine.Random.Range(0, list.Count)]);
		}

		public List<Enemy> SpawnEnemies(bool onlyElites, Vector3 position)
		{
			pos = position;
			return SpendCredits(!onlyElites);
		}

		public override List<Enemy> SpendCredits(bool useWeights = true)
		{
			List<Enemy> list = new List<Enemy>();
			while (credits > 0f)
			{
				EnemyCard randomCard = GetRandomCard(useWeights);
				if (randomCard == null)
				{
					break;
				}
				credits -= randomCard.cost;
				Vector3 enemySpawnPositionAroundPoint = SpawnPositions.GetEnemySpawnPositionAroundPoint(pos, 0f, 8f);
				if (enemySpawnPositionAroundPoint == SpawnPositions.INVALID_POS)
				{
					enemySpawnPositionAroundPoint = pos;
				}
				EEnemyFlag eEnemyFlag = EEnemyFlag.Challenge;
				if (randomCard.isElite)
				{
					eEnemyFlag |= EEnemyFlag.Elite;
				}
				Enemy item = EnemyManager.Instance.SpawnEnemy(randomCard.enemy, enemySpawnPositionAroundPoint, id, forceSpawn: true, eEnemyFlag);
				list.Add(item);
			}
			return list;
		}

		protected override List<EEnemy> GetEnemies()
		{
			return enemyPool;
		}

		public override float GetSummonInterval()
		{
			return 0f;
		}

		public override float GetBaseCreditsPerSecond()
		{
			return 0f;
		}

		public override float GetInitialCredits()
		{
			return EnemyManager.Instance.summonerController.stageSummoner.GetBaseCreditsPerSecondUncapped() * UnityEngine.Random.Range(3f, 5f);
		}

		public override int GetNumTargetEnemies()
		{
			return 999;
		}

		protected override bool UseDirectionBias()
		{
			return false;
		}

		protected override bool ForceSpawn()
		{
			return true;
		}
	}
}

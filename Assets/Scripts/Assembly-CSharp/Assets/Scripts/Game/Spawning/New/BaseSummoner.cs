using System.Collections.Generic;
using System.Linq;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Managers;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.Spawning.New
{
	public abstract class BaseSummoner
	{
		protected float credits;

		private List<EnemyCard> cards;

		private float giveCreditsTimer;

		private float spendCreditsTimer;

		public const int maxEnemiesPerSecond = 500;

		public const int maxEnemiesPerCycle = 200;

		protected int enemiesThisSecond;

		private int nextSecond;

		protected int id;

		public bool slowmode;

		private float slowmodeMultiplier = 0.5f;

		private float slowmodeOverAtTime;

		private bool isWaveMode;

		private float waveModeOverAtTime;

		private List<EnemyCard> waveModeCards;

		protected List<EEnemy> currentEnemies;

		private List<Enemy> spawnedEnemies = new List<Enemy>();

		public BaseSummoner(int id, List<EEnemy> defaultEnemies)
		{
			Init();
			currentEnemies = new List<EEnemy>(defaultEnemies);
			this.id = id;
			credits = GetInitialCredits();
			GenerateCardsForSummoner(GetEnemies());
			PlayerStatsNew.A_StatUpdate += OnStatUpdated;
			MyPlayer.A_PlayerInventoryInitialized += OnPlayerInventoryInitialized;
		}

		public void Cleanup()
		{
			PlayerStatsNew.A_StatUpdate -= OnStatUpdated;
			MyPlayer.A_PlayerInventoryInitialized -= OnPlayerInventoryInitialized;
		}

		public void Tick()
		{
			if (isWaveMode && MyTime.time >= waveModeOverAtTime)
			{
				isWaveMode = false;
			}
			float num = 1f;
			if (slowmode)
			{
				if (MyTime.time >= slowmodeOverAtTime)
				{
					slowmode = false;
				}
				else
				{
					num = slowmodeMultiplier;
				}
			}
			float num2 = MyTime.fixedDeltaTime * num;
			giveCreditsTimer += num2;
			spendCreditsTimer += num2;
			if (giveCreditsTimer >= 1f)
			{
				AddCredits();
				giveCreditsTimer = 0f;
			}
			if (spendCreditsTimer >= GetSummonInterval())
			{
				SpendCredits(useWeights: true);
				spendCreditsTimer = 0f;
			}
			if (MyTime.time > (float)nextSecond)
			{
				nextSecond = Mathf.CeilToInt(MyTime.time) + 1;
				enemiesThisSecond = 0;
			}
			TickExtra();
		}

		protected virtual void TickExtra()
		{
		}

		protected void GenerateCardsForSummoner(List<EEnemy> enemies)
		{
			cards = GenerateCards(enemies);
		}

		protected virtual List<EnemyCard> GenerateCards(List<EEnemy> enemies)
		{
			List<EnemyCard> list = new List<EnemyCard>();
			foreach (EEnemy enemy in enemies)
			{
				EnemyData enemyData = DataManager.Instance.GetEnemyData(enemy);
				EnemyCard item = new EnemyCard(enemyData, isElite: false);
				list.Add(item);
				EnemyCard item2 = new EnemyCard(enemyData, isElite: true);
				list.Add(item2);
			}
			list.Sort((EnemyCard card1, EnemyCard card2) => card1.cost.CompareTo(card2.cost));
			return list;
		}

		private void RefreshCardWeights()
		{
			foreach (EnemyCard card in cards)
			{
				card.RefreshWeightAndCost();
			}
			cards.Sort((EnemyCard card1, EnemyCard card2) => card1.cost.CompareTo(card2.cost));
		}

		public void AddCredits()
		{
			if (CanEarnCredits())
			{
				credits += GetCreditsPerSecond();
			}
		}

		public float GetCreditsPerSecond()
		{
			return GetBaseCreditsPerSecond() * GetMultiplier();
		}

		public virtual List<Enemy> SpendCredits(bool useWeights = true)
		{
			spawnedEnemies.Clear();
			int num = 0;
			while (credits > 0f && enemiesThisSecond < 500)
			{
				if (EnemyManager.Instance.HasMaxEnemies() && !ForceSpawn())
				{
					return spawnedEnemies;
				}
				EnemyCard randomCard = GetRandomCard(useWeights);
				if (randomCard == null)
				{
					return spawnedEnemies;
				}
				credits -= randomCard.cost;
				EEnemyFlag flag = randomCard.isElite ? EEnemyFlag.Elite : EEnemyFlag.None;
				Enemy item = EnemyManager.Instance.SpawnEnemy(randomCard.enemy, id, ForceSpawn(), flag, UseDirectionBias());
				spawnedEnemies.Add(item);
				enemiesThisSecond++;
				num++;
				if (num >= 200)
				{
					break;
				}
			}
			return spawnedEnemies;
		}

		protected EnemyCard GetRandomCard(bool useWeights)
		{
			List<EnemyCard> list = new List<EnemyCard>();
			foreach (EnemyCard item in isWaveMode ? waveModeCards : cards)
			{
				if (credits >= item.cost)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			if (!useWeights)
			{
				return list.OrderByDescending((EnemyCard c) => c.cost).FirstOrDefault();
			}
			float num = list.Sum((EnemyCard card) => card.weight);
			float num2 = (float)MyRandom.random.NextDouble() * num;
			float num3 = 0f;
			foreach (EnemyCard item2 in list)
			{
				num3 += item2.weight;
				if (num3 > num2)
				{
					return item2;
				}
			}
			return null;
		}

		public void SetSlowmode(float multiplier, float duration)
		{
			slowmodeMultiplier = multiplier;
			slowmode = true;
			slowmodeOverAtTime = MyTime.time + duration;
		}

		public void SetWaveMode(List<EEnemy> waveEnemies, float duration)
		{
			isWaveMode = true;
			waveModeOverAtTime = MyTime.time + duration;
			waveModeCards = GenerateCards(waveEnemies);
		}

		protected float GetMultiplier()
		{
			if (!UseMultiplier())
			{
				return 1f;
			}
			float stat = PlayerStats.GetStat(EStat.Difficulty);
			float stageMultiplier = CombatScaling.GetStageMultiplier();
			return 1f + stat * 0.7f + stageMultiplier * 0.4f;
		}

		protected virtual bool UseMultiplier()
		{
			return true;
		}

		private bool CanEarnCredits()
		{
			return !EnemyManager.Instance.HasMaxEnemies();
		}

		private void OnStatUpdated(EStat stat)
		{
			if (stat == EStat.EliteSpawnIncrease)
			{
				RefreshCardWeights();
			}
		}

		private void OnPlayerInventoryInitialized(PlayerInventory playerInventory)
		{
			RefreshCardWeights();
		}

		protected abstract void Init();

		protected abstract List<EEnemy> GetEnemies();

		public abstract float GetSummonInterval();

		public abstract float GetBaseCreditsPerSecond();

		public abstract float GetInitialCredits();

		public abstract int GetNumTargetEnemies();

		protected abstract bool UseDirectionBias();

		protected abstract bool ForceSpawn();
	}
}

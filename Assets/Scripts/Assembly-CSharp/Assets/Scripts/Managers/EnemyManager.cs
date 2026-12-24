using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Game.Combat.EnemyDebuffs;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Game.Spawning.New;
using Assets.Scripts.Objects.Pooling;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Managers
{
	public class EnemyManager : MonoBehaviour
	{
		public EnemyData testEnemy;

		public Dictionary<uint, Enemy> enemies = new Dictionary<uint, Enemy>();

		public Dictionary<Collider, Enemy> collidersToEnemies = new Dictionary<Collider, Enemy>();

		public Dictionary<GameObject, Enemy> gameobjectsToEnemies = new Dictionary<GameObject, Enemy>();

		private Dictionary<int, int> waveEnemies = new Dictionary<int, int>();

		private uint id;

		public static EnemyManager Instance;

		public bool enabledWaves;

		public SummonerController summonerController;

		private List<Enemy> stageBosses = new List<Enemy>();

		public static Action A_StageBossDied;

		public static int maxNumEnemiesPooled = 700;

		public int numEnemies;

		private float nextDebuffTickTime;

		private float zoomValue;

		private float currentValue;

		private bool started;

		public bool stageBossIsDead { get; private set; }

		private void Awake()
		{
			if (Instance != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			Instance = this;
			Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Combine(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(RemoveEnemy));
		}

		private void Start()
		{
			summonerController = new SummonerController();
		}

		private void OnDestroy()
		{
			if (!(Instance != this))
			{
				Enemy.A_EnemyReleasedFromPool = (Action<Enemy>)Delegate.Remove(Enemy.A_EnemyReleasedFromPool, new Action<Enemy>(RemoveEnemy));
				summonerController.Cleanup();
			}
		}

		public Enemy SpawnEnemy(EnemyData enemyData, int summonerId, bool forceSpawn, EEnemyFlag flag = EEnemyFlag.None, bool useDirectionBias = true)
		{
			Vector3 enemySpawnPosition = SpawnPositions.GetEnemySpawnPosition(enemyData, 50, useDirectionBias);
			if (enemySpawnPosition == SpawnPositions.INVALID_POS)
			{
				return null;
			}
			return SpawnEnemy(enemyData, enemySpawnPosition, summonerId, forceSpawn, flag);
		}

		public Enemy SpawnEnemy(EnemyData enemyData, Vector3 pos, int waveNumber, bool forceSpawn = false, EEnemyFlag flag = EEnemyFlag.None, bool canBeElite = true, float extraSizeMultiplier = 1f)
		{
			if (pos == SpawnPositions.INVALID_POS)
			{
				return null;
			}
			if (!forceSpawn && !CanSpawnEnemy())
			{
				return null;
			}
			GameObject gameObject = PoolManager.Instance.enemyPool.Get();
			if (gameObject == null)
			{
				return null;
			}
			if (!gameobjectsToEnemies.ContainsKey(gameObject))
			{
				gameobjectsToEnemies.Add(gameObject, gameObject.GetComponent<Enemy>());
			}
			GetEnemy(gameObject, out var enemy);
			enemy.InitEnemy(id++, enemyData, pos, waveNumber, flag, canBeElite, extraSizeMultiplier);
			enemies.Add(enemy.id, enemy);
			if (!collidersToEnemies.ContainsKey(enemy.collider))
			{
				collidersToEnemies.Add(enemy.collider, enemy);
			}
			if (!gameobjectsToEnemies.ContainsKey(enemy.gameObject))
			{
				gameobjectsToEnemies.Add(enemy.gameObject, enemy);
			}
			if (!waveEnemies.ContainsKey(waveNumber))
			{
				waveEnemies.Add(waveNumber, 0);
			}
			waveEnemies[waveNumber]++;
			numEnemies++;
			return enemy;
		}

		public Enemy SpawnBoss(EEnemy eEnemy, int summonerId, EEnemyFlag enemyFlag, Vector3 pos, float extraSizeMultiplier = 1f)
		{
			EnemyData enemyData = DataManager.Instance.GetEnemyData(eEnemy);
			Enemy enemy = SpawnEnemy(enemyData, pos, summonerId, forceSpawn: true, enemyFlag, canBeElite: false, extraSizeMultiplier);
			if (enemy == null)
			{
				return null;
			}
			if (eEnemy != EEnemy.GhostInvincible && GameManager.Instance.bossCurses > 0)
			{
				float swarmMultiplierHp = 1f + (float)GameManager.Instance.bossCurses * 0.16f;
				enemy.SetSwarmMultiplierHp(swarmMultiplierHp);
			}
			if (enemyFlag.HasFlagsAny(EEnemyFlag.StageBoss))
			{
				stageBosses.Add(enemy);
			}
			return enemy;
		}

		public void RemoveEnemy(Enemy enemy)
		{
			enemies.Remove(enemy.id);
			numEnemies--;
			if (waveEnemies.ContainsKey(enemy.waveNumber))
			{
				waveEnemies[enemy.waveNumber]--;
			}
			if (enemy.IsStageBoss())
			{
				stageBosses.Remove(enemy);
				if (stageBosses.Count <= 0)
				{
					StageBossDied();
				}
			}
		}

		private void StageBossDied()
		{
			stageBosses = new List<Enemy>();
			stageBossIsDead = true;
			A_StageBossDied?.Invoke();
		}

		public bool CanSpawnEnemy()
		{
			return numEnemies < GetNumMaxEnemies();
		}

		public bool HasMaxEnemies()
		{
			return numEnemies >= GetNumMaxEnemies();
		}

		public int GetNumMaxEnemies()
		{
			if (IsFinalSwarm())
			{
				if (MyTime.finalSwarmTimer >= 120f)
				{
					return 300;
				}
				return 400;
			}
			return 550;
		}

		public int GetNumEnemies()
		{
			return numEnemies;
		}

		public int GetEnemiesFromSummoner(int wave)
		{
			if (waveEnemies.ContainsKey(wave))
			{
				return waveEnemies[wave];
			}
			return 0;
		}

		public bool IsFinalSwarm()
		{
			if (summonerController != null)
			{
				return summonerController.IsFinalSwarm();
			}
			return false;
		}

		private void Update()
		{
			if (!MyTime.paused && !(MyPlayer.Instance == null) && MyPlayer.Instance.inventory != null && !MyPlayer.Instance.IsDead())
			{
				TestSpawnEnemy();
			}
		}

		private void FixedUpdate()
		{
			if (GameManager.Instance.GetAliveTime() <= 0f || MyTime.paused)
			{
				return;
			}
			if (MyTime.time >= nextDebuffTickTime)
			{
				nextDebuffTickTime = MyTime.time + DebuffUtility.debuffCooldownSeconds;
				foreach (Enemy value in enemies.Values)
				{
					value.DebuffTick();
				}
			}
			foreach (Enemy value2 in enemies.Values)
			{
				value2.MyFixedUpdate();
			}
			if (enabledWaves)
			{
				summonerController.Tick();
			}
		}

		public bool GetEnemy(Collider collider, out Enemy enemy)
		{
			bool flag = collidersToEnemies.TryGetValue(collider, out enemy);
			if (!flag)
			{
				MyLogger.LogErrorInBuild("AAH COLLIDER TO ENEMY FAILED? WTF?");
			}
			if (enemy != null)
			{
				return flag && !enemy.IsDeadOrDyingNextFrame();
			}
			return flag;
		}

		public bool GetEnemy(GameObject enemyObject, out Enemy enemy)
		{
			if (!gameobjectsToEnemies.TryGetValue(enemyObject, out enemy))
			{
				MyLogger.LogError("AAH COLLIDER TO ENEMY FAILED? WTF?");
				return false;
			}
			return true;
		}

		private void TestSpawnEnemy()
		{
		}
	}
}

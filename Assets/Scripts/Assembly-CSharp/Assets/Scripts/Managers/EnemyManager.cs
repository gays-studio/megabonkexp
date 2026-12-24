using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Game.Spawning.New;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Managers
{
	public class EnemyManager : MonoBehaviour
	{
		public EnemyData testEnemy;

		public Dictionary<uint, Enemy> enemies;

		public Dictionary<Collider, Enemy> collidersToEnemies;

		public Dictionary<GameObject, Enemy> gameobjectsToEnemies;

		private Dictionary<int, int> waveEnemies;

		private uint id;

		public static EnemyManager Instance;

		public bool enabledWaves;

		public SummonerController summonerController;

		private List<Enemy> stageBosses;

		public static Action A_StageBossDied;

		public static int maxNumEnemiesPooled;

		public int numEnemies;

		private float nextDebuffTickTime;

		private float zoomValue;

		private float currentValue;

		private bool started;

		public bool stageBossIsDead
		{
			[CompilerGenerated]
			get
			{
				throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22564D3) is corrupt (Return value is missing) and cannot be created as IL.");
			}
			[CompilerGenerated]
			private set
			{
			}
		}

		private void Awake()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225564D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		private void Start()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22557CD) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void OnDestroy()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225589D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Enemy SpawnEnemy(EnemyData enemyData, int summonerId, bool forceSpawn, EEnemyFlag flag = EEnemyFlag.None, bool useDirectionBias = true)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2255A1C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public Enemy SpawnEnemy(EnemyData enemyData, Vector3 pos, int waveNumber, bool forceSpawn = false, EEnemyFlag flag = EEnemyFlag.None, bool canBeElite = true, float extraSizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x2255AC4) is corrupt (Local local8 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
		}

		public Enemy SpawnBoss(EEnemy eEnemy, int summonerId, EEnemyFlag enemyFlag, Vector3 pos, float extraSizeMultiplier = 1f)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225615B) is corrupt (Mismatched instance parameter. Expecting an instance of DataManager, actually {'this' (function parameter, type Assets.Scripts.Managers.EnemyManager)}) and cannot be created as IL.");
		}

		public void RemoveEnemy(Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2256308) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void StageBossDied()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2256445) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public bool CanSpawnEnemy()
		{
			throw new AnalysisFailedException("An action of type LessThanRegisterSetAction at (0x2256566) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public bool HasMaxEnemies()
		{
			throw new AnalysisFailedException("An action of type GreaterThanOrEqualRegisterSetAction at (0x2256046) is corrupt (Missing a comparison argument) and cannot be created as IL.");
		}

		public int GetNumMaxEnemies()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2256597) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public int GetNumEnemies()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2256613) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public int GetEnemiesFromSummoner(int wave)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2256665) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool IsFinalSwarm()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22565F7) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void Update()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22566C2) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void FixedUpdate()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225697C) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool GetEnemy(Collider collider, out Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2256C6D) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public bool GetEnemy(GameObject enemyObject, out Enemy enemy)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x225609F) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		private void TestSpawnEnemy()
		{
		}

		public EnemyManager()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2256D79) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		static EnemyManager()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2256EBE) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

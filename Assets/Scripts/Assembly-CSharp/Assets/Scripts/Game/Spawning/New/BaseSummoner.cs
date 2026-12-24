using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;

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

		private float slowmodeMultiplier;

		private float slowmodeOverAtTime;

		private bool isWaveMode;

		private float waveModeOverAtTime;

		private List<EnemyCard> waveModeCards;

		protected List<EEnemy> currentEnemies;

		private List<Enemy> spawnedEnemies;

		public BaseSummoner(int id, List<EEnemy> defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B9A3C) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void Cleanup()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22B9D76) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void Tick()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22B9F27) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual void TickExtra()
		{
		}

		protected void GenerateCardsForSummoner(List<EEnemy> enemies)
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22B9CD8) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}

		protected virtual List<EnemyCard> GenerateCards(List<EEnemy> enemies)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BA36B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		private void RefreshCardWeights()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BA878) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void AddCredits()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BA1C1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetCreditsPerSecond()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BAC21) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public virtual List<Enemy> SpendCredits(bool useWeights = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BADFF) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected EnemyCard GetRandomCard(bool useWeights)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BB133) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public void SetSlowmode(float multiplier, float duration)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BB66E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		public void SetWaveMode(List<EEnemy> waveEnemies, float duration)
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22BB6E7) is corrupt (Instance or field is null) and cannot be created as IL.");
		}

		protected float GetMultiplier()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BAC79) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected virtual bool UseMultiplier()
		{
			return true;
		}

		private bool CanEarnCredits()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BAB9B) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private void OnStatUpdated(EStat stat)
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22BB823) is corrupt (One of the arguments is null) and cannot be created as IL.");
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

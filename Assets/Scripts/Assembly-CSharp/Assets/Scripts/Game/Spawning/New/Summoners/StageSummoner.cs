using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class StageSummoner : BaseSummoner
	{
		private List<EEnemy> enemyPool;

		private float capReduction;

		public bool AddEnemyToPoolAndPickNewCard(List<EEnemy> eEnemy, out EEnemy selectedEnemy)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BD427) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override void Init()
		{
		}

		protected override List<EEnemy> GetEnemies()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BF984) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public override float GetSummonInterval()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BF998) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public float GetBaseCreditsPerSecondUncapped()
		{
			throw new AnalysisFailedException("Writing IL for DivideRegByGlobalAction is not implemented.");
		}

		public override float GetBaseCreditsPerSecond()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BF9E6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override float GetInitialCredits()
		{
			return 0f;
		}

		public override int GetNumTargetEnemies()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BFEF0) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override bool UseDirectionBias()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C012F) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		protected override bool ForceSpawn()
		{
			return 0 != 0;
		}

		private bool IsGainingCredits()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BFB73) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private bool IsTargetEnemiesReached()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BFDB1) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public StageSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BBE23) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

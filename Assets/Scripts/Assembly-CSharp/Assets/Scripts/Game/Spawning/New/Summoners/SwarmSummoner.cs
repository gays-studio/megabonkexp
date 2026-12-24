using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class SwarmSummoner : BaseSummoner
	{
		private List<EEnemy> finalSwarmEnemies;

		public const float swarmSummonInterval = 0.5f;

		private int ghostTier;

		private bool hasSwappedEnemy;

		private List<Enemy> spawnedEnemies;

		private float swarmHpMultiplier;

		private float swarmSpeedMultiplier;

		protected override void Init()
		{
		}

		protected override void TickExtra()
		{
			throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x22C01DC) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override List<EEnemy> GetEnemies()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C055B) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type Assets.Scripts.Game.Spawning.New.Summoners.SwarmSummoner)}) and cannot be created as IL.");
		}

		public override float GetSummonInterval()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22C0588) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public override float GetBaseCreditsPerSecond()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C060E) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override float GetInitialCredits()
		{
			return 0f;
		}

		public override int GetNumTargetEnemies()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C0829) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type Assets.Scripts.Game.Spawning.New.Summoners.SwarmSummoner)}) and cannot be created as IL.");
		}

		protected override bool UseDirectionBias()
		{
			return true;
		}

		public override List<Enemy> SpendCredits(bool useWeights = true)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C0BBB) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		protected override bool ForceSpawn()
		{
			return 0 != 0;
		}

		public SwarmSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BE086) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

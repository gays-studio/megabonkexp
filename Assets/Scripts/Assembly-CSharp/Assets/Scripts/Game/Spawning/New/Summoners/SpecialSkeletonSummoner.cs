using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class SpecialSkeletonSummoner : BaseSummoner
	{
		public SpecialSkeletonSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BC2E0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		protected override void Init()
		{
		}

		protected override List<EEnemy> GetEnemies()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BF762) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public override List<Enemy> SpendCredits(bool useWeights = true)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BF87C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public override float GetSummonInterval()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BF908) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public override float GetBaseCreditsPerSecond()
		{
			return 0f;
		}

		public override float GetInitialCredits()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BF928) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.UnknownGlobalAddr) and cannot be created as IL.");
		}

		public override int GetNumTargetEnemies()
		{
			return 1;
		}

		protected override bool UseDirectionBias()
		{
			return 0 != 0;
		}

		protected override bool ForceSpawn()
		{
			return true;
		}

		protected override bool UseMultiplier()
		{
			return 0 != 0;
		}
	}
}

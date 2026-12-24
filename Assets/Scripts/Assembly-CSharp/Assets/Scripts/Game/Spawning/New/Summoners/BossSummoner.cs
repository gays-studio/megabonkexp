using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class BossSummoner : BaseSummoner
	{
		public BossSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22BEC10) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
		}

		protected override void Init()
		{
		}

		protected override List<EEnemy> GetEnemies()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BEC32) is corrupt (Return value has a type of System.Int32, expecting an object of type System.Collections.Generic.List`1<Actors.Enemies.EEnemy>) and cannot be created as IL.");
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
			return 0f;
		}

		public override int GetNumTargetEnemies()
		{
			return 0;
		}

		protected override bool UseDirectionBias()
		{
			return 0 != 0;
		}

		protected override bool ForceSpawn()
		{
			return true;
		}
	}
}

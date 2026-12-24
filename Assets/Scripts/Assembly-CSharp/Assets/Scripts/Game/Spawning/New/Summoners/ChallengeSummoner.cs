using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Actors.Enemies;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.Spawning.New.Summoners
{
	public class ChallengeSummoner : BaseSummoner
	{
		private List<EEnemy> enemyPool;

		private Vector3 pos;

		public ChallengeSummoner(int id, List<EEnemy> defaultEnemies) : base(id, defaultEnemies)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BECE2) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected override void Init()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BEDF5) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		public List<Enemy> SpawnEnemies(bool onlyElites, Vector3 position)
		{
			throw new AnalysisFailedException("No IL was generated.");
		}

		public override List<Enemy> SpendCredits(bool useWeights = true)
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x22BF289) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}

		protected override List<EEnemy> GetEnemies()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22BF4E4) is corrupt (Return value is missing) and cannot be created as IL.");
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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BF533) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public override int GetNumTargetEnemies()
		{
			return 999;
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

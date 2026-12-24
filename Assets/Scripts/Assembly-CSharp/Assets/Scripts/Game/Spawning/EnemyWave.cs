using System;
using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning
{
	[Serializable]
	public class EnemyWave
	{
		public EWaveType eWaveType;

		public List<EEnemy> enemies;

		public List<EnemyData> enemyDatas;

		public int waveTime;

		public int minNumEnemies;

		public float spawnInterval;

		public override string ToString()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22B57D0) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
		}

		public float EnemiesPerSecond()
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x22B57FA) is corrupt (Return value is missing) and cannot be created as IL.");
		}

		public EnemyWave()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22B580E) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

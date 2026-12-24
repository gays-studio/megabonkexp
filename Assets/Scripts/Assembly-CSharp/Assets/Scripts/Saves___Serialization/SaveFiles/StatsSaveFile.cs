using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Saves___Serialization.Progression;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Cpp2IlInjected;

namespace Assets.Scripts.Saves___Serialization.SaveFiles
{
	[Serializable]
	public class StatsSaveFile
	{
		public Dictionary<string, MyStat> stats;

		public Dictionary<EEnemy, EnemyLog> enemyLogs;

		public Dictionary<ESpeedrunTime, float> times;

		public void Init()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x222C6E6) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
		}

		public StatsSaveFile()
		{
			throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x222CF59) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
		}
	}
}

using System;
using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Timelines
{
	[Serializable]
	public class StageTimeline
	{
		public float stageTime;

		public float checkNewEnemyInterval;

		public List<EEnemy> startEnemies;

		public List<TimelineEvent> events;

		public EnemyData boss;

		public List<EEnemy> minibosses;

		public float GetStageTime()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BC941) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public void Sort()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22BEA71) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}
	}
}

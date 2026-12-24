using System;
using System.Collections.Generic;
using Actors.Enemies;
using Assets.Scripts.Managers;

namespace Assets.Scripts.Game.Spawning.New.Timelines
{
	[Serializable]
	public class StageTimeline
	{
		public float stageTime = 600f;

		public float checkNewEnemyInterval = 60f;

		public List<EEnemy> startEnemies;

		public List<TimelineEvent> events;

		public EnemyData boss;

		public List<EEnemy> minibosses;

		public float GetStageTime()
		{
			if (MapController.IsFinalBossStage())
			{
				return 600f;
			}
			return stageTime;
		}

		public void Sort()
		{
			events.Sort((TimelineEvent x, TimelineEvent y) => x.timeMinutes.CompareTo(y.timeMinutes));
		}
	}
}

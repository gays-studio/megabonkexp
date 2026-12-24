using System;
using System.Collections.Generic;
using Actors.Enemies;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Spawning.New.Timelines
{
	[Serializable]
	public class TimelineEvent
	{
		public ETimelineEvent eTimelineEvent;

		public List<EEnemy> enemies;

		public float timeMinutes;

		public float duration;

		public float GetTimeSeconds()
		{
			throw new AnalysisFailedException("An action of type MultiplyRegByGlobalAction at (0x22BCE41) is corrupt (Operand we were multiplying by is null or local made was stripped) and cannot be created as IL.");
		}
	}
}

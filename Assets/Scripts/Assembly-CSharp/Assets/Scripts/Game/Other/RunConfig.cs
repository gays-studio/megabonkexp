using System.Collections.Generic;
using Cpp2IlInjected;

namespace Assets.Scripts.Game.Other
{
	public class RunConfig
	{
		public MapData mapData;

		public StageData stageData;

		public int mapTierIndex;

		public ChallengeData challenge;

		public int musicTrackIndex;

		private Dictionary<int, float> tierSilverMultipliers;

		public float GetEnemyHp(float hp)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C0E18) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetEnemySpeed(float speed)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C0E88) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetEnemyDamage(float value)
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C0ED8) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		private int GetIndexToMultiplier()
		{
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C0E73) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public float GetSilverMultiplier()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C0F65) is corrupt (Don't know what method is being called) and cannot be created as IL.");
		}

		public string GetFormattedSilverMultiplier()
		{
			throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22C0FD1) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
		}

		public RunConfig()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C101C) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

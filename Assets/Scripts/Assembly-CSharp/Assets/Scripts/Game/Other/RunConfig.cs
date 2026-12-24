using System.Collections.Generic;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Utility;

namespace Assets.Scripts.Game.Other
{
	public class RunConfig
	{
		public MapData mapData;

		public StageData stageData;

		public int mapTierIndex;

		public ChallengeData challenge;

		public int musicTrackIndex = -1;

		private Dictionary<int, float> tierSilverMultipliers = new Dictionary<int, float>
		{
			{ 0, 1f },
			{ 1, 1.1f },
			{ 2, 1.2f }
		};

		public float GetEnemyHp(float hp)
		{
			switch (GetIndexToMultiplier())
			{
			case 0:
				return hp * 0.8f;
			case 1:
				return hp * 0.95f;
			case 2:
				return hp * 1.05f;
			default:
				return hp;
			}
		}

		public float GetEnemySpeed(float speed)
		{
			switch (GetIndexToMultiplier())
			{
			case 0:
				return speed * 0.85f;
			case 1:
				return speed * 0.98f;
			case 2:
				return speed * 1.065f;
			default:
				return speed;
			}
		}

		public float GetEnemyDamage(float value)
		{
			switch (GetIndexToMultiplier())
			{
			case 0:
				return value * 0.75f;
			case 1:
				return value * 0.95f;
			case 2:
				return value * 1.1f;
			default:
				return value;
			}
		}

		private int GetIndexToMultiplier()
		{
			if (mapData.eMap == EMap.Graveyard)
			{
				return 2;
			}
			return mapTierIndex;
		}

		public float GetSilverMultiplier()
		{
			float num = tierSilverMultipliers[mapTierIndex];
			if (challenge != null)
			{
				num += challenge.silverMultiplier - 1f;
			}
			return num;
		}

		public string GetFormattedSilverMultiplier()
		{
			return MyStringUtil.ShowOnlyDecimals(GetSilverMultiplier());
		}
	}
}

using Inventory__Items__Pickups;
using UnityEngine;

namespace Assets.Scripts.Saves___Serialization.Progression
{
	public class CharacterProgression
	{
		public int xp;

		public int numRuns;

		private float xpModifier;

		public void OnRunFinished(int xp)
		{
			this.xp += Mathf.RoundToInt((float)xp * xpModifier);
			numRuns++;
		}

		public int GetRank()
		{
			return XpUtility.XpToLevel(xp) + 1;
		}

		public bool HasStar()
		{
			return GetRank() >= 100;
		}

		public CharacterProgression()
		{
			xpModifier = 0.1f;
		}
	}
}

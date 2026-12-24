using System;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Game.MapGeneration
{
	[Serializable]
	public class RandomMapObject
	{
		public int amount;

		public int maxAmount;

		public float checkRadius;

		public float scaleMin;

		public float scaleMax;

		public float maxSlopeAngle;

		public float upOffset;

		public GameObject[] prefabs;

		public Vector3 randomRotationVector;

		public bool alignWithNormal;

		public int GetAmount()
		{
			if (maxAmount == 0)
			{
				return amount;
			}
			return MyRandom.random.Next(amount, maxAmount + 1);
		}

		public RandomMapObject()
		{
			amount = 10;
			checkRadius = 0.5f;
			scaleMin = 0.75f;
			scaleMax = 1.25f;
			maxSlopeAngle = 90f;
			randomRotationVector = new Vector3(0f, 1f, 0f);
		}
	}
}

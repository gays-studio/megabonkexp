using System;
using Cpp2IlInjected;
using UnityEngine;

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
			throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22C1607) is corrupt (One of the arguments is null) and cannot be created as IL.");
		}

		public RandomMapObject()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C1670) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

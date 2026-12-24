using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Assets.Scripts.Game.MapGeneration
{
	[Serializable]
	public class StageTilePrefabs
	{
		public GameObject[] flatTilePrefabs;

		public float populateTilesRatio;

		public GameObject[] mapSpecificTilesPrefabs;

		public int numSpecificTiles;

		public StageTilePrefabs()
		{
			throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22C16A0) is corrupt (Instance or field is null) and cannot be created as IL.");
		}
	}
}

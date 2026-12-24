using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class GenerateTileObjects : MonoBehaviour
{
	public GameObject tileObjectsParent;

	public GameObject bossSpawner;

	public GameObject bossSpawnerFinal;

	public GameObject graveyardBossPortal;

	public GameObject arrowPrefabTest;

	public void Generate(List<GameObject> allFlatTiles, StageData stageData)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D601C) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void MapSpecificTiles(List<GameObject> available, StageData stageData)
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x22D6CE5) is corrupt (FieldRead is null) and cannot be created as IL.");
	}
}

using System.Collections.Generic;
using System.Linq;
using Assets.Scripts._Data.MapsAndStages;
using Assets.Scripts.Managers;
using UnityEngine;
using Utility;

public class GenerateTileObjects : MonoBehaviour
{
	public GameObject tileObjectsParent;

	public GameObject bossSpawner;

	public GameObject bossSpawnerFinal;

	public GameObject graveyardBossPortal;

	public GameObject arrowPrefabTest;

	public void Generate(List<GameObject> allFlatTiles, StageData stageData)
	{
		if (tileObjectsParent != null)
		{
			UnityEngine.Object.DestroyImmediate(tileObjectsParent);
		}
		tileObjectsParent = new GameObject("TileObjectsParent");
		List<GameObject> list = new List<GameObject>(allFlatTiles);
		list.RemoveAt(0);
		GameObject gameObject = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		MapSpecificTiles(list, stageData);
		if (MapController.currentMap.eMap == EMap.Graveyard)
		{
			ProceduralTile component = gameObject.GetComponent<ProceduralTile>();
			Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(-component.parentDir), Vector3.up);
			UnityEngine.Object.Instantiate(graveyardBossPortal, gameObject.transform.position, rotation);
		}
		else if (MapController.IsLastStage())
		{
			UnityEngine.Object.Instantiate(bossSpawnerFinal, gameObject.transform.position, bossSpawnerFinal.transform.rotation);
		}
		else
		{
			UnityEngine.Object.Instantiate(bossSpawner, gameObject.transform.position, bossSpawner.transform.rotation);
		}
		GameObject[] flatTilePrefabs = stageData.stageTilePrefabs.flatTilePrefabs;
		if (flatTilePrefabs == null || flatTilePrefabs.Length == 0)
		{
			return;
		}
		List<Vector3> list2 = new List<Vector3>();
		int num = (int)((float)list.Count * stageData.stageTilePrefabs.populateTilesRatio);
		for (int i = 0; i < num; i++)
		{
			int index = MyRandom.random.Next(0, list.Count);
			list2.Add(list[index].transform.position);
			list.RemoveAt(index);
		}
		foreach (Vector3 item in list2)
		{
			int num2 = MyRandom.random.Next(0, flatTilePrefabs.Length);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(flatTilePrefabs[num2], item, flatTilePrefabs[num2].transform.rotation);
			gameObject2.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			gameObject2.SetActive(true);
			gameObject2.transform.SetParent(tileObjectsParent.transform);
		}
		MeshFilter[] componentsInChildren = tileObjectsParent.GetComponentsInChildren<MeshFilter>();
		foreach (MeshFilter meshFilter in componentsInChildren)
		{
			if (meshFilter.transform.parent != null && !meshFilter.gameObject.isStatic && !meshFilter.gameObject.CompareTag("Ignore"))
			{
				meshFilter.transform.SetParent(null);
			}
		}
		StaticBatchingUtility.Combine(tileObjectsParent);
	}

	private void MapSpecificTiles(List<GameObject> available, StageData stageData)
	{
		if (stageData.stageTilePrefabs.mapSpecificTilesPrefabs.Length == 0)
		{
			return;
		}
		List<int> list = Enumerable.Range(0, available.Count).OrderBy((int x) => UnityEngine.Random.value).ToList();
		List<GameObject> list2 = new List<GameObject>();
		int numSpecificTiles = stageData.stageTilePrefabs.numSpecificTiles;
		for (int i = 1; i < list.Count; i++)
		{
			int num = list[i];
			if (num == 0)
			{
				continue;
			}
			ProceduralTile component = available[num].GetComponent<ProceduralTile>();
			ProceduralTile component2 = available[num - 1].GetComponent<ProceduralTile>();
			if (component.isFlat)
			{
				Vector3 position = available[num].transform.position;
				_ = available[num].transform.rotation;
				Quaternion rotation = Quaternion.LookRotation(VectorExtensions.XZVector(component2.dir), Vector3.up);
				UnityEngine.Object.Instantiate(stageData.stageTilePrefabs.mapSpecificTilesPrefabs[0], position, rotation);
				list2.Add(available[num]);
				if (list2.Count >= numSpecificTiles)
				{
					break;
				}
			}
		}
		foreach (GameObject item in list2)
		{
			available.Remove(item);
		}
	}
}

using System.Collections;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using UnityEngine;

public class MapGenerationFinalBoss : MonoBehaviour
{
	public MapData testMapData;

	public StageData testStageData;

	public GameManager gameManager;

	public Transform spawnTransform;

	public GrassChunkManager grassRenderer;

	public GameObject colliderBox;

	public MinimapMesh minimapMesh;

	public GameObject spawnPortal;

	public MeshRenderer worldMeshRenderer;

	public MeshFilter worldMeshFilter;

	public MeshRenderer[] renderersForMaterial;

	public Light sunLight;

	private Vector3 spawnPosition;

	private Vector3 spawnDirection;

	private void Awake()
	{
		StartCoroutine(GenerateMap());
	}

	private IEnumerator GenerateMap()
	{
		UnityEngine.Random.Range(0, int.MaxValue);
		gameManager.CreateInstances();
		StageData currentStage = MapController.currentStage;
		MapData currentMap = MapController.currentMap;
		Vector3 zero = Vector3.zero;
		Vector3 vector = Vector3.one * 300f;
		spawnPosition = spawnTransform.position;
		spawnDirection = spawnTransform.forward;
		worldMeshRenderer.sharedMaterial = currentMap.finalStageMaterial;
		MeshRenderer[] array = renderersForMaterial;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sharedMaterial = currentMap.finalStageMaterial;
		}
		if (currentStage.grassMaterial != null && currentStage.grassPerChunk > 0)
		{
			grassRenderer.Set(currentStage.grassMaterial, currentStage.grassPerChunk);
			grassRenderer.gameObject.SetActive(value: true);
		}
		colliderBox.transform.position = zero + Vector3.down * vector.y * 0.5f + Vector3.down * 5f;
		colliderBox.transform.localScale = new Vector3(vector.x, vector.y + 200f, vector.z);
		MapInfo.mapBoundsLower = zero - vector * 0.5f;
		MapInfo.mapBoundsUpper = zero + vector * 0.5f;
		currentStage.ApplyFogAndSky(sunLight);
		currentStage.SpawnParticles();
		RenderSettings.fogDensity = 0.005f;
		minimapMesh.Set(worldMeshFilter.sharedMesh, currentStage.fogColor);
		yield break;
	}

	public GameObject Spawn()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(spawnPortal, spawnPosition, Quaternion.LookRotation(-spawnDirection));
		gameObject.GetComponent<SpawnPlayerPortal>().StartPortal();
		return gameObject;
	}
}

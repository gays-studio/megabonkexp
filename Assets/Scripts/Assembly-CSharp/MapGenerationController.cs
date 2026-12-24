using System;
using System.Collections;
using Assets.Scripts.Game.Spawning;
using Assets.Scripts.Managers;
using Assets.Scripts.MapGeneration;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using UnityEngine;

public class MapGenerationController : MonoBehaviour
{
	public MapData testMapData;

	public StageData testStageData;

	public ProceduralTileGeneration proceduralTileGeneration;

	public RandomObjectPlacer randomObjectPlacer;

	public GenerateTileObjects RandomTileObjects;

	public MinimapMesh minimapMesh;

	public GameObject colliderBox;

	public GameObject spawnPortal;

	public GameObject bossPortal;

	public GameObject spawnPlatform;

	public GameObject bossPortalFinal;

	public GameObject graveyardBossPortal;

	public GameManager gameManager;

	public SpawnInteractables interactablesSpawner;

	public GrassChunkManager grassRenderer;

	public MapEdges mapEdges;

	public MeshRenderer proceduralMeshRenderer;

	public Water water;

	public GameObject proceduralMapWorldEdges;

	public MapGenerator proceduralMapMeshGenerator;

	public static Action A_GenerationComplete;

	public static Action A_PreGeneration;

	public Light sunLight;

	public static bool isGenerating;

	[Space(10f)]
	[Header("Graveyard / Crypt")]
	public GameObject cryptParent;

	public GameObject cryptExitOutside;

	public RsgController rsgController;

	public int testSeed;

	public static int mapSeed;

	public static Vector3 tileSpawnPosition { get; private set; }

	public static Vector3 tileSpawnDir { get; private set; }

	private void Awake()
	{
		if (MapController.currentStage == null)
		{
			MyLogger.LogError("Testing map");
			MapController.TestMap(testMapData, testStageData);
		}
		StartCoroutine(GenerateMap());
	}

	private void CryptGeneration(int seed, out Vector3 spawnPos, out Vector3 spawnDir)
	{
		cryptParent.SetActive(value: true);
		rsgController.Generate(seed, RsgController.EDungeonType.Normal, out float traversalTime);
		rsgController.rsgEnd.SetTeleportTransform(tileSpawnPosition, tileSpawnDir, -tileSpawnDir);
		gameManager.StartDungeon(traversalTime);
		Transform transform = proceduralTileGeneration.flatTiles[proceduralTileGeneration.flatTiles.Count - 1].transform;
		Vector3 vector = VectorExtensions.XZVector(-transform.GetComponent<ProceduralTile>().parentDir);
		rsgController.roomBoss.interactableGhostBossLeave.SetTeleportTransform(transform.position + vector * 15f, vector);
		UnityEngine.Object.Instantiate(cryptExitOutside, tileSpawnPosition, Quaternion.LookRotation(tileSpawnDir)).SetActive(value: true);
		spawnPos = rsgController.rsgStart.spawnTransform.position;
		spawnDir = rsgController.rsgStart.spawnTransform.forward;
	}

	private IEnumerator GenerateMap()
	{
		A_PreGeneration?.Invoke();
		isGenerating = true;
		mapSeed = UnityEngine.Random.Range(0, int.MaxValue);
		Mesh worldMesh = null;
		gameManager.CreateInstances();
		StageData stageData = MapController.currentStage;
		MapData mapData = MapController.currentMap;
		Vector3 worldSize = Vector3.zero;
		Vector3 worldCenter = Vector3.zero;
		Vector3 spawnPosition = Vector3.zero;
		Vector3 spawnDirection = Vector3.zero;
		cryptParent.SetActive(value: false);
		if (mapData.mapType == EMapType.Tiles)
		{
			spawnPosition = proceduralTileGeneration.Generate(out spawnDirection, stageData, MapController.currentStage.mapParameters);
			tileSpawnPosition = spawnPosition;
			tileSpawnDir = spawnDirection;
			worldSize = proceduralTileGeneration.GetWorldSize();
			worldCenter = proceduralTileGeneration.GetWorldCenter();
			RandomTileObjects.Generate(proceduralTileGeneration.flatTiles, stageData);
			worldMesh = proceduralTileGeneration.collider.GetComponent<MeshFilter>().sharedMesh;
			if (mapData.eMap == EMap.Graveyard)
			{
				CryptGeneration(mapSeed, out spawnPosition, out spawnDirection);
			}
			UnityEngine.Object.Instantiate(spawnPortal, spawnPosition, Quaternion.LookRotation(-spawnDirection)).GetComponent<SpawnPlayerPortal>().StartPortal();
			if (stageData.mapEdgeFillType == MapEdgeFillType.None)
			{
				mapEdges.Set(worldCenter, worldSize, stageData);
			}
		}
		else if (mapData.mapType == EMapType.ProceduralMesh)
		{
			water.gameObject.SetActive(value: true);
			water.Set(mapData, stageData);
			if (!stageData.proceduralTerrainData.useFalloff)
			{
				proceduralMapWorldEdges.SetActive(value: true);
				proceduralMapWorldEdges.transform.localScale *= stageData.proceduralMapScale;
				yield return null;
			}
			proceduralMapMeshGenerator.gameObject.SetActive(value: true);
			proceduralMapMeshGenerator.GenerateMap(mapData, stageData, mapSeed);
			spawnDirection = Vector3.forward * 20f;
			worldMesh = proceduralMapMeshGenerator.display.meshFilter.sharedMesh;
			worldSize = proceduralMapMeshGenerator.display.meshCollider.bounds.size;
			worldCenter = new Vector3(0f, worldSize.y * 0.5f, 0f);
			minimapMesh.transform.localScale = proceduralMapMeshGenerator.display.meshRenderer.transform.localScale;
			proceduralMeshRenderer.material = stageData.triplanarMaterial;
		}
		yield return null;
		Vector3 worldAreaNew = new Vector3(worldSize.x, 1f, worldSize.z);
		Vector3 worldCenterNew = worldCenter + Vector3.up * (worldSize.y * 0.5f + 50f);
		float worldAreaMagnitude = worldAreaNew.x * worldAreaNew.z;
		randomObjectPlacer.size = worldAreaNew;
		randomObjectPlacer.center = worldCenterNew;
		randomObjectPlacer.Generate(stageData.randomMapObjects, 1f);
		yield return null;
		randomObjectPlacer.GenerateInteractables(mapData);
		yield return null;
		if (mapData.mapType == EMapType.ProceduralMesh)
		{
			PlayerCamera playerCamera = UnityEngine.Object.FindAnyObjectByType<PlayerCamera>(FindObjectsInactive.Include);
			bool flag = false;
			for (int i = 0; i < 50; i++)
			{
				spawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter + Vector3.up * 999f, worldSize, 5f, GameManager.Instance.whatIsGround, out Vector3 _, 9999, onlyUseGroundLayer: true, debug: false, canSpawnInWater: false, 10f);
				spawnPosition += Vector3.up * 2f;
				spawnDirection = VectorExtensions.XZVector(UnityEngine.Random.insideUnitSphere).normalized;
				for (int j = 0; j < 6; j++)
				{
					Vector3 vector = Quaternion.AngleAxis((float)j * 60f, Vector3.up) * spawnDirection;
					Vector3 vector2 = spawnPosition + Vector3.up * 3.5f + vector * 3f;
					Vector3 portalOffsetPosition = playerCamera.GetPortalOffsetPosition(-vector);
					float maxDistance = Vector3.Distance(vector2, vector2 + portalOffsetPosition);
					if (!Physics.SphereCast(vector2, 0.25f, -vector, out RaycastHit _, maxDistance, GameManager.Instance.whatIsGroundAndObjects))
					{
						spawnDirection = vector;
						flag = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(spawnPlatform, spawnPosition, spawnPlatform.transform.rotation);
			UnityEngine.Object.Instantiate(spawnPortal, spawnPosition + spawnDirection * 3f, Quaternion.LookRotation(-spawnDirection)).GetComponent<SpawnPlayerPortal>().StartPortal();
			gameObject.GetComponent<MeshRenderer>().material = stageData.triplanarMaterial;
			Vector3 objectSpawnPosition = SpawnPositions.GetObjectSpawnPosition(worldCenter + Vector3.up * 999f, worldSize, 5f, GameManager.Instance.whatIsGround, out Vector3 _, 9999, onlyUseGroundLayer: true, debug: false, canSpawnInWater: false, 10f);
			GameObject gameObject2 = (MapController.IsLastStage() ? bossPortalFinal : bossPortal);
			UnityEngine.Object.Instantiate(gameObject2, objectSpawnPosition, gameObject2.transform.rotation);
		}
		interactablesSpawner.SetArea(worldAreaNew, worldCenterNew, worldAreaMagnitude);
		interactablesSpawner.SpawnShit();
		if (stageData.grassMaterial != null && stageData.grassPerChunk > 0)
		{
			grassRenderer.Set(stageData.grassMaterial, stageData.grassPerChunk);
			grassRenderer.gameObject.SetActive(value: true);
		}
		colliderBox.transform.position = worldCenter + Vector3.down * worldSize.y * 0.5f + Vector3.down * 20f;
		Vector3 vector3 = new Vector3(worldSize.x, worldSize.y + 200f, worldSize.z);
		if (mapData.mapType == EMapType.Tiles)
		{
			vector3 *= 1.55f;
		}
		else if (mapData.mapType == EMapType.ProceduralMesh)
		{
			vector3 *= 1.2f;
		}
		colliderBox.transform.localScale = vector3;
		MapInfo.mapBoundsLower = worldCenter - worldSize * 0.5f;
		MapInfo.mapBoundsUpper = worldCenter + worldSize * 0.5f;
		MapInfo.mapCenter = worldCenter;
		MapInfo.mapSize = worldSize;
		stageData.ApplyFogAndSky(sunLight);
		stageData.SpawnParticles();
		minimapMesh.Set(worldMesh, stageData.fogColor);
		isGenerating = false;
		A_GenerationComplete?.Invoke();
	}
}

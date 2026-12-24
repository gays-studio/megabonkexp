using UnityEngine;

public class MapGenerator : MonoBehaviour
{
	public enum DrawMode
	{
		NoiseMap = 0,
		Mesh = 1,
		FalloffMap = 2,
		ColorMap = 3
	}

	public DrawMode drawMode;

	public TerrainData terrainData;

	public NoiseData noiseData;

	public TextureData textureData;

	[Range(0f, 6f)]
	public int levelOfDetail;

	private static int seed = 105;

	public bool autoUpdate;

	private float[,] falloffMap;

	public static int mapChunkSize = 241;

	public static int worldScale = 12;

	public GameObject mesh;

	public static MapGenerator Instance;

	public static float[,] staticNoiseMap;

	public float[,] heightMap;

	public MapDisplay display { get; private set; }

	private void Awake()
	{
		Instance = this;
		textureData.UpdateMeshHeights(terrainData.minHeight, terrainData.maxHeight);
	}

	private void OnValuesUpdated()
	{
		if (!(this == null) && !(base.gameObject == null) && base.gameObject.activeInHierarchy && !Application.isPlaying)
		{
			GenerateMap();
			DrawMapInEditor();
		}
	}

	public void GenerateMap(MapData mapData, StageData stageData, int seed = 105)
	{
		mesh.transform.localScale = new Vector3(4f * stageData.proceduralMapScale, 8f * stageData.proceduralMapScale, 4f * stageData.proceduralMapScale);
		terrainData = stageData.proceduralTerrainData;
		noiseData = stageData.proceduralNoiseData;
		GenerateMap(seed);
	}

	public void GenerateMap(int seed = 105)
	{
		heightMap = GeneratePerlinNoiseMap(seed);
		textureData.UpdateMeshHeights(terrainData.minHeight, terrainData.maxHeight);
		display = UnityEngine.Object.FindObjectOfType<MapDisplay>();
		if (drawMode == DrawMode.NoiseMap)
		{
			display.DrawTexture(TextureGenerator.TextureFromHeightMap(heightMap));
		}
		else if (drawMode == DrawMode.Mesh)
		{
			display.DrawMesh(MeshGenerator.GenerateTerrainMesh(heightMap, terrainData.heightMultiplier, terrainData.heightCurve, levelOfDetail));
		}
		else if (drawMode == DrawMode.FalloffMap)
		{
			display.DrawTexture(TextureGenerator.TextureFromHeightMap(FalloffGenerator.GenerateFalloffMap(mapChunkSize)));
		}
		else if (drawMode == DrawMode.ColorMap)
		{
			display.DrawTexture(TextureGenerator.ColorTextureFromHeightMap(heightMap, textureData));
		}
		textureData.UpdateMeshHeights(terrainData.minHeight, terrainData.maxHeight);
	}

	public float[,] GeneratePerlinNoiseMap(NoiseData noiseData, int seed, bool useFalloffMap)
	{
		float[,] array = Noise.GenerateNoiseMap(mapChunkSize, mapChunkSize, seed, noiseData.noiseScale, noiseData.octaves, noiseData.persistance, noiseData.lacunarity, noiseData.blend, noiseData.blendStrength, noiseData.offset);
		if (useFalloffMap)
		{
			if (falloffMap == null)
			{
				falloffMap = FalloffGenerator.GenerateFalloffMap(mapChunkSize);
			}
			for (int i = 0; i < mapChunkSize; i++)
			{
				for (int j = 0; j < mapChunkSize; j++)
				{
					if (terrainData.useFalloff)
					{
						array[j, i] = Mathf.Clamp01(array[j, i] - falloffMap[j, i]);
					}
				}
			}
		}
		return array;
	}

	public float[,] GeneratePerlinNoiseMap(int seed)
	{
		float[,] array = Noise.GenerateNoiseMap(mapChunkSize, mapChunkSize, seed, noiseData.noiseScale, noiseData.octaves, noiseData.persistance, noiseData.lacunarity, noiseData.blend, noiseData.blendStrength, noiseData.offset);
		if (terrainData.useFalloff)
		{
			if (falloffMap == null)
			{
				falloffMap = FalloffGenerator.GenerateFalloffMap(mapChunkSize);
			}
			for (int i = 0; i < mapChunkSize; i++)
			{
				for (int j = 0; j < mapChunkSize; j++)
				{
					if (terrainData.useFalloff)
					{
						array[j, i] = Mathf.Clamp01(array[j, i] - falloffMap[j, i]);
					}
				}
			}
		}
		return array;
	}

	public void DrawMapInEditor()
	{
		float[,] array = GeneratePerlinNoiseMap(0);
		MapDisplay mapDisplay = UnityEngine.Object.FindObjectOfType<MapDisplay>();
		if (drawMode == DrawMode.NoiseMap)
		{
			mapDisplay.DrawTexture(TextureGenerator.TextureFromHeightMap(array));
		}
		else if (drawMode == DrawMode.Mesh)
		{
			mapDisplay.DrawMesh(MeshGenerator.GenerateTerrainMesh(array, terrainData.heightMultiplier, terrainData.heightCurve, levelOfDetail));
		}
		else if (drawMode == DrawMode.FalloffMap)
		{
			mapDisplay.DrawTexture(TextureGenerator.TextureFromHeightMap(FalloffGenerator.GenerateFalloffMap(mapChunkSize)));
		}
	}

	private void OnValidate()
	{
		if (terrainData != null)
		{
			terrainData.OnValuesUpdate -= OnValuesUpdated;
			terrainData.OnValuesUpdate += OnValuesUpdated;
		}
		if (noiseData != null)
		{
			noiseData.OnValuesUpdate -= OnValuesUpdated;
			noiseData.OnValuesUpdate += OnValuesUpdated;
		}
	}
}

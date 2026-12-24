using System.Runtime.CompilerServices;
using Cpp2IlInjected;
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

	private static int seed;

	public bool autoUpdate;

	private float[,] falloffMap;

	public static int mapChunkSize;

	public static int worldScale;

	public GameObject mesh;

	public static MapGenerator Instance;

	public static float[,] staticNoiseMap;

	public float[,] heightMap;

	public MapDisplay display
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x234D0D4) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
			throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234D0E4) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
		}
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x234D13C) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void OnValuesUpdated()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234D24F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void GenerateMap(MapData mapData, StageData stageData, int seed = 105)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234D72E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void GenerateMap(int seed = 105)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234D346) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public float[,] GeneratePerlinNoiseMap(NoiseData noiseData, int seed, bool useFalloffMap)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234DD92) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public float[,] GeneratePerlinNoiseMap(int seed)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234D7DB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void DrawMapInEditor()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234D631) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234E635) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	static MapGenerator()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234E94B) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

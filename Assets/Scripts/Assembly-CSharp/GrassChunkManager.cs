using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class GrassChunkManager : MonoBehaviour
{
	private struct GrassInstance
	{
		public Vector3 position;

		public float rotationY;
	}

	private struct GrassData
	{
		public Matrix4x4 transform;
	}

	public Mesh grassMesh;

	public Material grassMaterial;

	public int grassPerChunk;

	public int chunkSize;

	public int renderDistance;

	public float yThreshold;

	public LayerMask layerMask;

	public bool testWithoutPlayer;

	private int currentGrassPerChunk;

	private Vector2Int currentChunk;

	private Dictionary<Vector2Int, List<GrassInstance>> precomputedGrassPositions;

	private List<GrassData> allGrassDataList;

	private ComputeBuffer allGrassBuffer;

	private ComputeBuffer argsBuffer;

	private readonly uint[] args;

	public void Set(Material material, int grassPerChunk)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2162A98) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2162B2F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void Start()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2162C75) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x216304C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Vector2Int GetPlayerChunk()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216319D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void UpdateChunks()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x21633C6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void GenerateGrassForChunk(Vector2Int chunkCoord)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2163B46) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void RebuildGrassBuffer()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2163E75) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RenderGrass()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2163946) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool GetTerrainHeight(float x, float z, out float height)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x216454D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}

	private void UpdateGrassQuality(int quality)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2162E2A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnSettingUpdated(string setting, object oldValue, object newValue)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2164699) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2164763) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDrawGizmosSelected()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21648D9) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public GrassChunkManager()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2164B29) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

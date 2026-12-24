using System.Collections.Generic;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Cpp2IlInjected;
using UnityEngine;

public class ProceduralTileGeneration : MonoBehaviour
{
	public int debugSeed;

	public GameObject stairsMesh;

	public GameObject flatTile;

	public GameObject slopeTile;

	public GameObject ceilingTile;

	public GameObject wallFlat;

	public GameObject wallLeftUp;

	public GameObject wallLeftDown;

	public GameObject wallLeftCross;

	public List<GameObject> tiles;

	public List<GameObject> flatTiles;

	public List<GameObject> fillTiles;

	public GameObject collider;

	private StageData currentStage;

	private MapParameters currentMapParameters;

	public StageData testStage;

	public MapParameters testMapParameters;

	public GameObject newRoot;

	public GameObject tilesParent;

	public ProceduralTile[][] proceduralTiles;

	public Vector3 Generate(out Vector3 firstTileDirection, StageData stageData, MapParameters mapParameters, bool useDebugSeed = false)
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x235071C) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	public Vector3 TilePositionToWorldPosition(Vector2Int pos)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235119B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void FillHoles()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2350F4D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillHole(Vector2Int pos1, Vector2Int pos2)
	{
		throw null;
	}

	private void FillWallSlopeToFlat(int heightDifference, Vector2Int position, int height, Vector2Int globalDir, bool isFirstPieceSloped, bool useEdgeTextures = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23520BD) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillWallSlopToSlop(int heightDifference, Vector2Int position, int height, Vector2Int globalDir)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanOrEqualToAction at (0x235231C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public GameObject InstantiateTile(Vector2Int pos, int height, GameObject tilePrefab, Vector3 direction, Vector3 parentDir)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235250C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public GameObject InstantiateTile(Vector2Int pos, int height, int yDir, Vector2Int direction)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2352C52) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (5)) and cannot be created as IL.");
	}

	private void InstantiateFillTile(Vector2Int pos, int height, GameObject tilePrefab, Vector2Int direction, Vector2Int globalDirection, EFillType fillType, bool flip = false, bool useEdgeTexture = false)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2351E3C) is corrupt (ConstantDefinition: Don't know how to get IL to load a Cpp2IL.Analysis.ResultModels.StackPointer) and cannot be created as IL.");
	}

	private void FillEdges()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x235115B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillEdgesIsland()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2352C85) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillEdgesWalls()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2352F98) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillEdgesTrees()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2353417) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void FillEdge(Vector2Int pos1, int desiredHeightOffset, bool isFacingOut, Vector2Int dir, bool useEdgeTextures = false)
	{
		throw null;
	}

	private Vector3 GetMapToZeroPositionOffset()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23511FB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetWorldSize()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2353BB9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Vector3 GetWorldCenter()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2353EC7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void ClearTiles()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2350DC1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

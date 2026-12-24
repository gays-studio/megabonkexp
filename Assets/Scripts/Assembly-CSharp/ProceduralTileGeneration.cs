using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Assets.Scripts.Utility;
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
		currentStage = stageData;
		currentMapParameters = mapParameters;
		ClearTiles();
		proceduralTiles = new ProceduralTile[mapParameters.size][];
		tiles = new List<GameObject>();
		flatTiles = new List<GameObject>();
		for (int i = 0; i < mapParameters.size; i++)
		{
			proceduralTiles[i] = new ProceduralTile[mapParameters.size];
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		int num = (useDebugSeed ? debugSeed : UnityEngine.Random.Range(0, int.MaxValue));
		NodeTree nodeTree = Maze.Generate(mapParameters.size, mapParameters.size, num);
		debugSeed = num;
		MazeHeightGenerator.GenerateHeight(this, nodeTree, num, mapParameters);
		Vector2Int vector2Int = nodeTree.children[0].position - nodeTree.position;
		firstTileDirection = new Vector3(vector2Int.x, 0f, vector2Int.y);
		stopwatch.Stop();
		MyLogger.Log($"Path generation took {stopwatch.ElapsedMilliseconds} ms.");
		stopwatch.Restart();
		FillHoles();
		stopwatch.Stop();
		MyLogger.Log($"Rendering took {stopwatch.ElapsedMilliseconds} ms.");
		FillEdges();
		List<GameObject> list = tiles.Concat(fillTiles).ToList();
		if (collider != null)
		{
			UnityEngine.Object.DestroyImmediate(collider);
		}
		collider = MeshColliderCombiner.CombineMeshes(list);
		if (tilesParent != null)
		{
			UnityEngine.Object.DestroyImmediate(tilesParent);
		}
		tilesParent = new GameObject("Tiles Parent");
		foreach (GameObject item in list)
		{
			item.transform.SetParent(tilesParent.transform);
		}
		StaticBatchingUtility.Combine(tilesParent);
		return TilePositionToWorldPosition(nodeTree.position);
	}

	public Vector3 TilePositionToWorldPosition(Vector2Int pos)
	{
		Vector3 mapToZeroPositionOffset = GetMapToZeroPositionOffset();
		return new Vector3(pos.x * currentMapParameters.scaledTileWidth, 0f, pos.y * currentMapParameters.scaledTileWidth) + mapToZeroPositionOffset;
	}

	public void FillHoles()
	{
		if (fillTiles != null)
		{
			foreach (GameObject fillTile in fillTiles)
			{
				UnityEngine.Object.DestroyImmediate(fillTile);
			}
		}
		fillTiles = new List<GameObject>();
		for (int i = 0; i < currentMapParameters.size; i++)
		{
			for (int j = 0; j < currentMapParameters.size; j++)
			{
				FillHole(new Vector2Int(i, j), new Vector2Int(i + 1, j));
				FillHole(new Vector2Int(i, j), new Vector2Int(i, j + 1));
			}
		}
	}

	private void FillHole(Vector2Int pos1, Vector2Int pos2)
	{
		int num = currentMapParameters.size - 1;
		if (pos2.y > num || pos2.x > num || pos1.x > num || pos1.y > num)
		{
			return;
		}
		ProceduralTile proceduralTile = proceduralTiles[pos1.x][pos1.y];
		ProceduralTile proceduralTile2 = proceduralTiles[pos2.x][pos2.y];
		Vector2Int vector2Int = pos2 - pos1;
		TileEdge edge = proceduralTile.GetEdge(vector2Int);
		Vector2Int vector2Int2 = -vector2Int;
		TileEdge edge2 = proceduralTile2.GetEdge(vector2Int2);
		int num2 = proceduralTile.posY + edge.offsetHeight;
		int num3 = proceduralTile2.posY + edge2.offsetHeight - num2;
		EFillType fillType = EFillType.Nothing;
		Vector2Int direction = vector2Int;
		if (num3 != 0 && edge.type == ETileEdgeType.Flat && edge2.type == ETileEdgeType.Flat)
		{
			int num4 = num2;
			if (num3 < 0)
			{
				num4 = num2 - 1;
				direction = vector2Int2;
			}
			int num5 = Mathf.Abs(num3);
			float num6 = Mathf.Sign(num3);
			for (int i = 0; i < num5; i++)
			{
				num2 = (int)((float)num4 + (float)i * num6);
				if (i == 0 && i == num5 - 1)
				{
					fillType = EFillType.Both;
				}
				else if (i == 0)
				{
					fillType = ((num3 > 0) ? EFillType.Bottom : EFillType.Top);
				}
				else if (i == num5 - 1)
				{
					fillType = ((num3 > 0) ? EFillType.Top : EFillType.Bottom);
				}
				else
				{
					fillType = EFillType.Nothing;
				}
				InstantiateFillTile(pos1, num2, wallFlat, direction, vector2Int, fillType);
			}
		}
		if (edge.type == ETileEdgeType.SlopeLeft && edge2.type == ETileEdgeType.Flat)
		{
			if (num3 < 0)
			{
				fillType = EFillType.Top;
			}
			if (num3 > 0)
			{
				fillType = EFillType.Bottom;
			}
			if (num3 == 0 || num3 == 1)
			{
				fillType = EFillType.Both;
			}
			GameObject tilePrefab = ((num3 > 0) ? wallLeftUp : wallLeftDown);
			if (num3 != 0)
			{
				FillWallSlopeToFlat(num3, pos1, num2, vector2Int, isFirstPieceSloped: true);
			}
			InstantiateFillTile(pos1, num2, tilePrefab, direction, vector2Int, fillType);
		}
		else if (edge.type == ETileEdgeType.Flat && edge2.type == ETileEdgeType.SlopeLeft)
		{
			GameObject tilePrefab2 = ((num3 < 0) ? wallLeftUp : wallLeftDown);
			int posY = proceduralTile2.posY;
			if (num3 < 0)
			{
				fillType = EFillType.Bottom;
			}
			if (num3 > 0)
			{
				fillType = EFillType.Top;
			}
			if (num3 == 0 || num3 == -1)
			{
				fillType = EFillType.Both;
			}
			if (num3 != 0)
			{
				FillWallSlopeToFlat(num3, pos1, num2, vector2Int, isFirstPieceSloped: false);
			}
			InstantiateFillTile(pos1, posY, tilePrefab2, vector2Int2, vector2Int, fillType);
		}
		else if (edge.type == ETileEdgeType.Flat && edge2.type == ETileEdgeType.SlopeRight)
		{
			GameObject tilePrefab3 = ((num3 < 0) ? wallLeftUp : wallLeftDown);
			int posY2 = proceduralTile2.posY;
			if (num3 < 0)
			{
				fillType = EFillType.Bottom;
			}
			if (num3 > 0)
			{
				fillType = EFillType.Top;
			}
			if (num3 == 0 || num3 == -1)
			{
				fillType = EFillType.Both;
			}
			if (num3 != 0)
			{
				FillWallSlopeToFlat(num3, pos1, num2, vector2Int, isFirstPieceSloped: false);
			}
			InstantiateFillTile(pos1, posY2, tilePrefab3, vector2Int2, vector2Int, fillType, flip: true);
		}
		else if (edge.type == ETileEdgeType.SlopeRight && edge2.type == ETileEdgeType.Flat)
		{
			if (num3 < 0)
			{
				fillType = EFillType.Top;
			}
			if (num3 > 0)
			{
				fillType = EFillType.Bottom;
			}
			if (num3 == 0 || num3 == 1)
			{
				fillType = EFillType.Both;
			}
			GameObject tilePrefab4 = ((num3 > 0) ? wallLeftUp : wallLeftDown);
			if (num3 != 0)
			{
				FillWallSlopeToFlat(num3, pos1, num2, vector2Int, isFirstPieceSloped: true);
			}
			InstantiateFillTile(pos1, num2, tilePrefab4, direction, vector2Int, fillType, flip: true);
		}
		else if (num3 != 0 && edge.type == ETileEdgeType.SlopeRight && edge2.type == ETileEdgeType.SlopeLeft)
		{
			GameObject tilePrefab5 = ((num3 < 0) ? wallLeftDown : wallLeftUp);
			GameObject tilePrefab6 = ((num3 < 0) ? wallLeftUp : wallLeftDown);
			EFillType fillType2 = ((num3 < 0) ? EFillType.Top : EFillType.Bottom);
			EFillType fillType3 = ((num3 < 0) ? EFillType.Bottom : EFillType.Top);
			InstantiateFillTile(pos1, num2, tilePrefab5, vector2Int, vector2Int, fillType2, flip: true);
			InstantiateFillTile(pos1, num2 + num3, tilePrefab6, vector2Int2, vector2Int, fillType3);
			if (num3 > 1 || num3 < -1)
			{
				FillWallSlopToSlop(num3, pos1, num2, vector2Int);
			}
		}
		else if (num3 != 0 && edge.type == ETileEdgeType.SlopeLeft && edge2.type == ETileEdgeType.SlopeRight)
		{
			GameObject tilePrefab7 = ((num3 < 0) ? wallLeftDown : wallLeftUp);
			GameObject tilePrefab8 = ((num3 < 0) ? wallLeftUp : wallLeftDown);
			EFillType fillType4 = ((num3 < 0) ? EFillType.Top : EFillType.Bottom);
			EFillType fillType5 = ((num3 < 0) ? EFillType.Bottom : EFillType.Top);
			InstantiateFillTile(pos1, num2, tilePrefab7, vector2Int, vector2Int, fillType4);
			InstantiateFillTile(pos1, num2 + num3, tilePrefab8, vector2Int2, vector2Int, fillType5, flip: true);
			if (num3 > 1 || num3 < -1)
			{
				FillWallSlopToSlop(num3, pos1, num2, vector2Int);
			}
		}
		else if (edge.type == ETileEdgeType.SlopeRight && edge2.type == ETileEdgeType.SlopeRight)
		{
			GameObject tilePrefab9;
			GameObject gameObject;
			EFillType fillType6;
			EFillType fillType7;
			if (num3 == 0)
			{
				tilePrefab9 = wallLeftCross;
				gameObject = null;
				fillType6 = EFillType.Bottom;
				fillType7 = EFillType.Top;
			}
			else if (num3 < 0)
			{
				tilePrefab9 = wallLeftDown;
				gameObject = wallLeftUp;
				fillType6 = EFillType.Top;
				fillType7 = EFillType.Bottom;
			}
			else
			{
				tilePrefab9 = wallLeftUp;
				gameObject = wallLeftDown;
				fillType6 = EFillType.Bottom;
				fillType7 = EFillType.Top;
			}
			InstantiateFillTile(pos1, num2, tilePrefab9, vector2Int, vector2Int, fillType6, flip: true);
			if (gameObject != null)
			{
				InstantiateFillTile(pos1, num2 + num3, gameObject, vector2Int2, vector2Int, fillType7, flip: true);
			}
			if (num3 > 1 || num3 < -1)
			{
				FillWallSlopToSlop(num3, pos1, num2, vector2Int);
			}
		}
		else if (edge.type == ETileEdgeType.SlopeLeft && edge2.type == ETileEdgeType.SlopeLeft)
		{
			GameObject tilePrefab10;
			GameObject gameObject2;
			EFillType fillType8;
			EFillType fillType9;
			if (num3 == 0)
			{
				tilePrefab10 = wallLeftCross;
				gameObject2 = null;
				fillType8 = EFillType.Bottom;
				fillType9 = EFillType.Top;
			}
			else if (num3 < 0)
			{
				tilePrefab10 = wallLeftDown;
				gameObject2 = wallLeftUp;
				fillType8 = EFillType.Top;
				fillType9 = EFillType.Bottom;
			}
			else
			{
				tilePrefab10 = wallLeftUp;
				gameObject2 = wallLeftDown;
				fillType8 = EFillType.Bottom;
				fillType9 = EFillType.Top;
			}
			InstantiateFillTile(pos1, num2, tilePrefab10, vector2Int, vector2Int, fillType8);
			if (gameObject2 != null)
			{
				InstantiateFillTile(pos1, num2 + num3, gameObject2, vector2Int2, vector2Int, fillType9);
			}
			if (num3 > 1 || num3 < -1)
			{
				FillWallSlopToSlop(num3, pos1, num2, vector2Int);
			}
		}
	}

	private void FillWallSlopeToFlat(int heightDifference, Vector2Int position, int height, Vector2Int globalDir, bool isFirstPieceSloped, bool useEdgeTextures = false)
	{
		Vector2Int direction = ((heightDifference < 0) ? (-globalDir) : globalDir);
		int num = Mathf.Abs(heightDifference);
		int num2 = 0;
		if (heightDifference < 0)
		{
			if (!isFirstPieceSloped)
			{
				num--;
			}
		}
		else if (isFirstPieceSloped)
		{
			num2 = 1;
		}
		int num3 = ((heightDifference < 0) ? (height - 1) : height);
		float num4 = Mathf.Sign(heightDifference);
		for (int i = num2; i < num; i++)
		{
			EFillType fillType = EFillType.Nothing;
			if (isFirstPieceSloped)
			{
				if (i == num - 1)
				{
					fillType = ((heightDifference > 0) ? EFillType.Top : EFillType.Bottom);
				}
			}
			else if (i == num2)
			{
				fillType = ((heightDifference > 0) ? EFillType.Bottom : EFillType.Top);
			}
			InstantiateFillTile(position, num3 + (int)((float)i * num4), wallFlat, direction, globalDir, fillType, flip: false, useEdgeTextures);
		}
	}

	private void FillWallSlopToSlop(int heightDifference, Vector2Int position, int height, Vector2Int globalDir)
	{
		if (heightDifference < 0)
		{
			heightDifference++;
		}
		else if (heightDifference > 0)
		{
			heightDifference--;
		}
		int num = ((heightDifference >= 0) ? (height + 1) : (height - 1));
		Vector2Int direction = ((heightDifference < 0) ? (-globalDir) : globalDir);
		float num2 = ((heightDifference < 0) ? (-1f) : 1f);
		int num3 = Mathf.Abs(heightDifference);
		for (int i = 0; i < num3; i++)
		{
			InstantiateFillTile(position, num + (int)((float)i * num2), wallFlat, direction, globalDir, EFillType.Nothing);
		}
	}

	public GameObject InstantiateTile(Vector2Int pos, int height, GameObject tilePrefab, Vector3 direction, Vector3 parentDir)
	{
		Vector3 vector = new Vector3(pos.x * currentMapParameters.scaledTileWidth, height * currentMapParameters.scaledTileHeight, pos.y * currentMapParameters.scaledTileWidth);
		Vector3 mapToZeroPositionOffset = GetMapToZeroPositionOffset();
		bool flag = tilePrefab == flatTile;
		Quaternion rotation = ((flag || direction == Vector3.zero) ? Quaternion.LookRotation(Vector3.forward) : Quaternion.LookRotation(direction));
		Vector3 position = vector + mapToZeroPositionOffset;
		GameObject gameObject = UnityEngine.Object.Instantiate(tilePrefab, position, rotation);
		proceduralTiles[pos.x][pos.y] = gameObject.GetComponent<ProceduralTile>();
		proceduralTiles[pos.x][pos.y].SetPosY(height, currentStage, flag, direction, parentDir);
		tiles.Add(gameObject);
		gameObject.transform.localScale = tilePrefab.transform.localScale * currentMapParameters.scale;
		if (tilePrefab == flatTile)
		{
			flatTiles.Add(gameObject);
		}
		if (!flag && currentStage.m_stairs != null && tilePrefab != ceilingTile)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(stairsMesh, position, rotation);
			gameObject2.transform.SetParent(gameObject.transform);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.GetComponent<TileStairs>().Set(currentStage);
		}
		return gameObject;
	}

	public GameObject InstantiateTile(Vector2Int pos, int height, int yDir, Vector2Int direction)
	{
		Vector3 direction2 = new Vector3(direction.x, 0f, direction.y);
		GameObject tilePrefab = ((yDir == 0) ? flatTile : slopeTile);
		return InstantiateTile(pos, height, tilePrefab, direction2, Vector3.zero);
	}

	private void InstantiateFillTile(Vector2Int pos, int height, GameObject tilePrefab, Vector2Int direction, Vector2Int globalDirection, EFillType fillType, bool flip = false, bool useEdgeTexture = false)
	{
		Vector3 position = new Vector3(pos.x * currentMapParameters.scaledTileWidth + globalDirection.x * currentMapParameters.scale, height * currentMapParameters.scale, pos.y * currentMapParameters.scaledTileWidth + globalDirection.y * currentMapParameters.scale) + GetMapToZeroPositionOffset();
		Quaternion rotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));
		GameObject gameObject = UnityEngine.Object.Instantiate(tilePrefab, position, rotation);
		gameObject.GetComponent<FillTile>().SetFillType(fillType, currentStage, useEdgeTexture);
		fillTiles.Add(gameObject);
		Vector3 localScale = tilePrefab.transform.localScale * currentMapParameters.scale;
		if (flip)
		{
			localScale.x = 0f - localScale.x;
		}
		gameObject.transform.localScale = localScale;
	}

	private void FillEdges()
	{
		switch (currentStage.mapEdgeFillType)
		{
		case MapEdgeFillType.Island:
			FillEdgesIsland();
			break;
		case MapEdgeFillType.Walls:
			FillEdgesWalls();
			break;
		case MapEdgeFillType.Trees:
			FillEdgesTrees();
			break;
		}
	}

	private void FillEdgesIsland()
	{
		int num = int.MaxValue;
		ProceduralTile[][] array = proceduralTiles;
		foreach (ProceduralTile[] array2 in array)
		{
			foreach (ProceduralTile proceduralTile in array2)
			{
				if (proceduralTile.posY <= num)
				{
					num = proceduralTile.posY;
				}
			}
		}
		int num2 = num - 1;
		for (int k = 0; k < currentMapParameters.size; k++)
		{
			int desiredHeightOffset = num2 - proceduralTiles[k][0].posY;
			FillEdge(new Vector2Int(k, 0), desiredHeightOffset, isFacingOut: true, Vector2Int.down);
		}
		for (int l = 0; l < currentMapParameters.size; l++)
		{
			int desiredHeightOffset2 = num2 - proceduralTiles[currentMapParameters.size - 1][l].posY;
			FillEdge(new Vector2Int(currentMapParameters.size - 1, l), desiredHeightOffset2, isFacingOut: true, Vector2Int.right);
		}
		for (int m = 0; m < currentMapParameters.size; m++)
		{
			int desiredHeightOffset3 = num2 - proceduralTiles[m][currentMapParameters.size - 1].posY;
			FillEdge(new Vector2Int(m, currentMapParameters.size - 1), desiredHeightOffset3, isFacingOut: true, Vector2Int.up);
		}
		for (int n = 0; n < currentMapParameters.size; n++)
		{
			int desiredHeightOffset4 = num2 - proceduralTiles[0][n].posY;
			FillEdge(new Vector2Int(0, n), desiredHeightOffset4, isFacingOut: true, Vector2Int.left);
		}
	}

	private void FillEdgesWalls()
	{
		int num = int.MinValue;
		ProceduralTile[][] array = proceduralTiles;
		foreach (ProceduralTile[] array2 in array)
		{
			foreach (ProceduralTile proceduralTile in array2)
			{
				if (proceduralTile.posY >= num)
				{
					num = proceduralTile.posY;
				}
			}
		}
		int num2 = num + 2;
		for (int k = 0; k < currentMapParameters.size; k++)
		{
			int desiredHeightOffset = num2 - proceduralTiles[k][0].posY;
			FillEdge(new Vector2Int(k, 0), desiredHeightOffset, isFacingOut: false, Vector2Int.up, useEdgeTextures: true);
		}
		for (int l = 0; l < currentMapParameters.size; l++)
		{
			int desiredHeightOffset2 = num2 - proceduralTiles[currentMapParameters.size - 1][l].posY;
			FillEdge(new Vector2Int(currentMapParameters.size - 1, l), desiredHeightOffset2, isFacingOut: false, Vector2Int.left, useEdgeTextures: true);
		}
		for (int m = 0; m < currentMapParameters.size; m++)
		{
			int desiredHeightOffset3 = num2 - proceduralTiles[m][currentMapParameters.size - 1].posY;
			FillEdge(new Vector2Int(m, currentMapParameters.size - 1), desiredHeightOffset3, isFacingOut: false, Vector2Int.down, useEdgeTextures: true);
		}
		for (int n = 0; n < currentMapParameters.size; n++)
		{
			int desiredHeightOffset4 = num2 - proceduralTiles[0][n].posY;
			FillEdge(new Vector2Int(0, n), desiredHeightOffset4, isFacingOut: false, Vector2Int.right, useEdgeTextures: true);
		}
		for (int num3 = 0; num3 < currentMapParameters.size; num3++)
		{
			for (int num4 = 0; num4 < currentMapParameters.size; num4++)
			{
				InstantiateTile(new Vector2Int(num3, num4), num2, ceilingTile, Vector3.zero, Vector3.zero).transform.Rotate(Vector3.forward, 180f);
			}
		}
	}

	private void FillEdgesTrees()
	{
		for (int i = 0; i < currentMapParameters.size; i++)
		{
			FillEdge(new Vector2Int(i, 0), 2, isFacingOut: false, Vector2Int.up, useEdgeTextures: true);
		}
		for (int j = 0; j < currentMapParameters.size; j++)
		{
			FillEdge(new Vector2Int(currentMapParameters.size - 1, j), 2, isFacingOut: false, Vector2Int.left, useEdgeTextures: true);
		}
		for (int k = 0; k < currentMapParameters.size; k++)
		{
			FillEdge(new Vector2Int(k, currentMapParameters.size - 1), 2, isFacingOut: false, Vector2Int.down, useEdgeTextures: true);
		}
		for (int l = 0; l < currentMapParameters.size; l++)
		{
			FillEdge(new Vector2Int(0, l), 2, isFacingOut: false, Vector2Int.right, useEdgeTextures: true);
		}
	}

	private void FillEdge(Vector2Int pos1, int desiredHeightOffset, bool isFacingOut, Vector2Int dir, bool useEdgeTextures = false)
	{
		int num = currentMapParameters.size - 1;
		if (pos1.x > num || pos1.y > num)
		{
			return;
		}
		ProceduralTile proceduralTile = proceduralTiles[pos1.x][pos1.y];
		Vector2Int vector2Int = (isFacingOut ? dir : (-dir));
		TileEdge edge = proceduralTile.GetEdge(vector2Int);
		int num2 = proceduralTile.posY + edge.offsetHeight;
		EFillType fillType = EFillType.Nothing;
		Vector2Int direction = vector2Int;
		if (desiredHeightOffset != 0 && edge.type == ETileEdgeType.Flat)
		{
			int num3 = num2;
			if (desiredHeightOffset < 0)
			{
				num3 = num2 - 1;
				direction = -vector2Int;
			}
			int num4 = Mathf.Abs(desiredHeightOffset);
			float num5 = Mathf.Sign(desiredHeightOffset);
			for (int i = 0; i < num4; i++)
			{
				num2 = (int)((float)num3 + (float)i * num5);
				if (i == 0 && i == num4 - 1)
				{
					fillType = EFillType.Both;
				}
				else if (i == 0)
				{
					fillType = ((desiredHeightOffset > 0) ? EFillType.Bottom : EFillType.Top);
				}
				else if (i == num4 - 1)
				{
					fillType = ((desiredHeightOffset > 0) ? EFillType.Top : EFillType.Bottom);
				}
				else
				{
					fillType = EFillType.Nothing;
				}
				InstantiateFillTile(pos1, num2, wallFlat, direction, vector2Int, fillType, flip: false, useEdgeTextures);
			}
		}
		if (edge.type == ETileEdgeType.SlopeRight)
		{
			if (desiredHeightOffset < 0)
			{
				fillType = EFillType.Top;
			}
			if (desiredHeightOffset > 0)
			{
				fillType = EFillType.Bottom;
			}
			if (desiredHeightOffset == 0 || desiredHeightOffset == 1)
			{
				fillType = EFillType.Both;
			}
			GameObject tilePrefab = ((desiredHeightOffset > 0) ? wallLeftUp : wallLeftDown);
			if (desiredHeightOffset != 0)
			{
				FillWallSlopeToFlat(desiredHeightOffset, pos1, num2, vector2Int, isFirstPieceSloped: true, useEdgeTextures);
			}
			InstantiateFillTile(pos1, num2, tilePrefab, direction, vector2Int, fillType, flip: true, useEdgeTextures);
		}
		else if (edge.type == ETileEdgeType.SlopeLeft)
		{
			if (desiredHeightOffset < 0)
			{
				fillType = EFillType.Top;
			}
			if (desiredHeightOffset > 0)
			{
				fillType = EFillType.Bottom;
			}
			if (desiredHeightOffset == 0 || desiredHeightOffset == 1)
			{
				fillType = EFillType.Both;
			}
			GameObject tilePrefab2 = ((desiredHeightOffset > 0) ? wallLeftUp : wallLeftDown);
			if (desiredHeightOffset != 0)
			{
				FillWallSlopeToFlat(desiredHeightOffset, pos1, num2, vector2Int, isFirstPieceSloped: true, useEdgeTextures);
			}
			InstantiateFillTile(pos1, num2, tilePrefab2, direction, vector2Int, fillType, flip: false, useEdgeTextures);
		}
	}

	private Vector3 GetMapToZeroPositionOffset()
	{
		int num = currentMapParameters.scaledTileWidth / 2 - currentMapParameters.size * currentMapParameters.scaledTileWidth / 2;
		return new Vector3(num, 0f, num);
	}

	public Vector3 GetWorldSize()
	{
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (GameObject tile in tiles)
		{
			if (tile.transform.position.y < (float)num)
			{
				num = (int)tile.transform.position.y;
			}
			if (tile.transform.position.y > (float)num2)
			{
				num2 = (int)tile.transform.position.y;
			}
		}
		int num3 = currentMapParameters.scaledTileWidth * currentMapParameters.size;
		return new Vector3(num3, num2 - num, num3);
	}

	public Vector3 GetWorldCenter()
	{
		int num = int.MaxValue;
		int num2 = int.MinValue;
		foreach (GameObject tile in tiles)
		{
			if (tile.transform.position.y < (float)num)
			{
				num = (int)tile.transform.position.y;
			}
			if (tile.transform.position.y > (float)num2)
			{
				num2 = (int)tile.transform.position.y;
			}
		}
		float y = (float)num + (float)(num2 - num) * 0.5f;
		return new Vector3(0f, y, 0f);
	}

	private void ClearTiles()
	{
		if (tiles == null)
		{
			return;
		}
		foreach (GameObject tile in tiles)
		{
			UnityEngine.Object.DestroyImmediate(tile);
		}
	}
}

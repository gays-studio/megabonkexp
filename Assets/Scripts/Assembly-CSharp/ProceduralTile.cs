using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.MapGeneration.ProceduralTiles;
using Cpp2IlInjected;
using UnityEngine;

[Serializable]
public class ProceduralTile : MonoBehaviour
{
	public List<TileEdge> edges;

	public Renderer renderer;

	private Vector2Int[] globalDirections;

	public int posY;

	public bool isFlat;

	public Vector3 dir
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235047A) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public Vector3 parentDir
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x235049A) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public TileEdge GetEdge(Vector2Int globalDirection)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2350277) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetGlobalRotation(Vector2Int direction)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2350430) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Vector2Int GlobalToLocalDirection(Vector2Int dir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23503D6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetPosY(int y, StageData stageData, bool isFlat, Vector3 dir, Vector3 parentDir)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23504D7) is corrupt (Mismatched instance parameter. Expecting an instance of StageData, actually {'this' (function parameter, type ProceduralTile)}) and cannot be created as IL.");
	}

	public int GetY()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2350503) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public ProceduralTile()
	{
		throw new AnalysisFailedException("An action of type AllocateArrayAction at (0x235053F) is corrupt (Missing created local or type of array) and cannot be created as IL.");
	}
}

using Cpp2IlInjected;
using UnityEngine;

public class RsgPiece : MonoBehaviour
{
	public bool mirror;

	public bool reverse;

	public Transform start;

	public Transform end;

	public Transform lowestPoint;

	public GameObject children;

	public MeshFilter meshFilter;

	public MeshCollider newCollider;

	[Range(0f, 1f)]
	public float complexity;

	public int traverseTime;

	private BoxCollider boundsCollider;

	private Bounds bounds;

	private bool mirrored;

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234A93F) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Bounds GetBounds()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2347E8D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public float GetLowestCordY()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234A819) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Mirror()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23479D1) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetCollider()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234A78E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private Mesh MirrorMesh(Mesh mesh)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234AA6E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public RsgPiece()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x234AB90) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

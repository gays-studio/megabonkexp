using Cpp2IlInjected;
using UnityEngine;

public class MeshData
{
	public Vector3[] vertices;

	public int[] triangles;

	public Vector2[] uvs;

	private int triangleIndex;

	public MeshData(int meshWidth, int meshHeight)
	{
		throw new AnalysisFailedException("An action of type Implicit4ByteFieldReadAction at (0x234E9BF) is corrupt (Local local7 has been stripped out for being unused, so doesn't have a variable.) and cannot be created as IL.");
	}

	public void AddTriangle(int a, int b, int c)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234EA48) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public Mesh CreateMesh()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x234D05D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

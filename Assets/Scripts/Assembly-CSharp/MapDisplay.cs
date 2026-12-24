using Cpp2IlInjected;
using UnityEngine;

public class MapDisplay : MonoBehaviour
{
	public Renderer textureRender;

	public MeshFilter meshFilter;

	public MeshRenderer meshRenderer;

	public MeshCollider meshCollider;

	public void DrawTexture(Texture2D texture)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234CF3E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void DrawMesh(MeshData meshData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x234CFD7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

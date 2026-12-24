using Cpp2IlInjected;
using UnityEngine;

public class MinimapMesh : MonoBehaviour
{
	public MeshRenderer meshRenderer;

	public MeshFilter meshFilter;

	public void Set(Mesh mesh, Color fogColor)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234EF33) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private Color GetSaturatedColor(Color color)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x234F01D) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (4)) and cannot be created as IL.");
	}
}

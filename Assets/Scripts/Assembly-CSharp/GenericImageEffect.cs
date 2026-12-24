using Cpp2IlInjected;
using UnityEngine;

[ExecuteInEditMode]
public class GenericImageEffect : MonoBehaviour
{
	public Material material;

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BF99D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

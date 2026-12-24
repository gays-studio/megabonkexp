using Cpp2IlInjected;
using UnityEngine;

[ExecuteInEditMode]
public class ColorblindSimulationImageEffect : MonoBehaviour
{
	public Material material;

	public ColorDeficiencyType selectedDeficiency;

	private ColorDeficiencyType currentDeficiency;

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21BF78D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x21BF859) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

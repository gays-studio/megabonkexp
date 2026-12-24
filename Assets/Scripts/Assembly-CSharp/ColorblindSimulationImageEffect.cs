using UnityEngine;

[ExecuteInEditMode]
public class ColorblindSimulationImageEffect : MonoBehaviour
{
	public Material material;

	public ColorDeficiencyType selectedDeficiency;

	private ColorDeficiencyType currentDeficiency;

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (material != null)
		{
			Graphics.Blit(src, dest, material);
		}
		else
		{
			Graphics.Blit(src, dest);
		}
	}

	private void Update()
	{
		if (selectedDeficiency != currentDeficiency)
		{
			if (material == null)
			{
				Debug.Log("ColorblindSimulationImageEffect:: Cannot change deficiency type, no material set.");
				selectedDeficiency = currentDeficiency;
			}
			else if (!material.HasProperty("_Deficiency"))
			{
				Debug.Log("ColorblindSimulationImageEffect:: The set material is not compatible with this script.");
				selectedDeficiency = currentDeficiency;
			}
			else
			{
				material.SetInt("_Deficiency", (int)selectedDeficiency);
				currentDeficiency = selectedDeficiency;
			}
		}
	}
}

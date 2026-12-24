using Assets.Scripts.MapGeneration;
using UnityEngine;

public class MinimapMesh : MonoBehaviour
{
	public MeshRenderer meshRenderer;

	public MeshFilter meshFilter;

	public void Set(Mesh mesh, Color fogColor)
	{
		base.gameObject.SetActive(value: true);
		meshFilter.sharedMesh = mesh;
		Material sharedMaterial = meshRenderer.sharedMaterial;
		sharedMaterial.SetFloat("_MinDistance", MapInfo.mapBoundsLower.y);
		sharedMaterial.SetFloat("_MaxDistance", MapInfo.mapBoundsUpper.y);
	}

	private Color GetSaturatedColor(Color color)
	{
		Color.RGBToHSV(color, out var H, out var S, out var V);
		S = 1f;
		return Color.HSVToRGB(H, S, V, hdr: true);
	}
}

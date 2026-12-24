using MK.Toon;
using UnityEngine;

public class TestDeleteMe : MonoBehaviour
{
	private Material[] activeMaterials;

	public Color colorFreeze;

	public Color poisonColor;

	private void Start()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		activeMaterials = new Material[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			activeMaterials[i] = componentsInChildren[i].sharedMaterial;
		}
	}

	private void Update()
	{
	}

	private void SetColorBleed()
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			Properties.iridescence.SetValue(material, Iridescence.On);
			Properties.iridescenceColor.SetValue(material, Color.red);
			Properties.iridescenceSize.SetValue(material, 0.18f);
		}
	}

	private void SetNothing()
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			Properties.iridescence.SetValue(material, Iridescence.Off);
		}
	}

	private void SetColorFreeze()
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			Properties.iridescence.SetValue(material, Iridescence.On);
			Properties.iridescenceColor.SetValue(material, colorFreeze);
			Properties.iridescenceSize.SetValue(material, 0.18f);
		}
	}

	private void SetPoison()
	{
		Material[] array = activeMaterials;
		foreach (Material material in array)
		{
			Properties.iridescence.SetValue(material, Iridescence.On);
			Properties.iridescenceColor.SetValue(material, poisonColor);
			Properties.iridescenceSize.SetValue(material, 0.5f);
		}
	}
}

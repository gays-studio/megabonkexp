using System;
using Assets.Scripts.Managers;
using UnityEngine;

public class ObjectStageMaterial : MonoBehaviour
{
	[Serializable]
	public class StageMaterial
	{
		public int stageIndex;

		public Material material;
	}

	public StageMaterial[] stageMaterials;

	public MeshRenderer meshRenderer;

	private void Start()
	{
		int stageIndex = MapController.GetStageIndex();
		StageMaterial[] array = stageMaterials;
		foreach (StageMaterial stageMaterial in array)
		{
			if (stageMaterial.stageIndex == stageIndex)
			{
				meshRenderer.material = stageMaterial.material;
				break;
			}
		}
	}

	private void OnValidate()
	{
		if (meshRenderer == null)
		{
			meshRenderer = GetComponent<MeshRenderer>();
		}
	}
}

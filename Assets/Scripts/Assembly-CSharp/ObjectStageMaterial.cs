using System;
using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DA1D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DA302) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

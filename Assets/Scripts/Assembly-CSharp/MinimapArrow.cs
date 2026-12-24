using Cpp2IlInjected;
using UnityEngine;

public class MinimapArrow : MonoBehaviour
{
	public Transform target;

	public MeshRenderer meshRenderer;

	private void Update()
	{
		UpdateBossArrow();
	}

	private void UpdateBossArrow()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2370B5C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private bool IsVisible()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2371098) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

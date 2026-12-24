using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class AegisRenderer : MonoBehaviour
{
	public GameObject prefab;

	private List<GameObject> prefabs;

	public float forwardOffset;

	private bool inited;

	private int maxAmount;

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218F994) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetAmount(int amount)
	{
		throw new AnalysisFailedException("An action of type JumpIfLessThanOrEqualToAction at (0x218FA8A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void HideAll()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x218FDF1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public AegisRenderer()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x218FF19) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

using System;
using Cpp2IlInjected;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
	public float time;

	public Action OnDestroy;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23541C5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void DestroySelf()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23541F7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

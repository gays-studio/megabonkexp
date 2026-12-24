using System;
using Cpp2IlInjected;
using UnityEngine;

public class TubeWarning : MonoBehaviour
{
	public ParticleSystem ps;

	private float timer;

	private float fixedTimer;

	private float warningTime;

	private Action completeAction;

	private bool done;

	public void Set(float radius, float length, float time, Action completeAction)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22D0980) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D0AA3) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ReleaseToPool()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D0C01) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

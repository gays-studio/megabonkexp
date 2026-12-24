using System;
using Cpp2IlInjected;
using UnityEngine;

public class CircleWarning : MonoBehaviour
{
	public float warningTime;

	public Transform filler;

	private float defaultProjectorSize;

	private float timer;

	private Action finishAction;

	private Vector3 desiredScale;

	public void Set(float radius, float warningTime, Action finishAction)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x22D05EB) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D072D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ReleaseToPool()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22D0881) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public CircleWarning()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x22D0940) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

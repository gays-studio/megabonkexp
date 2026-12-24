using Cpp2IlInjected;
using UnityEngine;

public class DisableAfterTime : MonoBehaviour
{
	public float disableDelay;

	private float disableAtTime;

	private void OnEnable()
	{
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23542D1) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public DisableAfterTime()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2354360) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

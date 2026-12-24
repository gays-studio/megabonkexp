using System;
using Cpp2IlInjected;
using UnityEngine;

public class SmokeAndShakeObject : MonoBehaviour
{
	[Range(0.5f, 3f)]
	public float shakeStrength;

	private float readyAtTime;

	private float maxDistanceToPlayer;

	private float minSpeed;

	private float maxSpeed;

	public static Action<float> A_Impact;

	private void OnCollisionEnter(Collision other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2356F0D) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public SmokeAndShakeObject()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23571B0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

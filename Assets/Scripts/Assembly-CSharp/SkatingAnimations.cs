using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class SkatingAnimations : MonoBehaviour
{
	public Animator animator;

	private PlayerMovement playerMovement;

	public AudioSource skateSfx;

	private string lastAnimationName;

	private float maxVolume;

	private float skateVolumeBoost;

	private float idleThreshold;

	private Queue<float> speedChangeQueue;

	private Queue<float> rotationChangeQueue;

	private float previousSpeed;

	private Vector3 previousForward;

	private int averageFrameCount;

	private float speedChangeThreshold;

	private float rotationChangeThreshold;

	private float nextKickTime;

	private float minKickInterval;

	private float maxKickInterval;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21896E5) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2189778) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void Kick()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2189A70) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2189B84) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public SkatingAnimations()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x218A831) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

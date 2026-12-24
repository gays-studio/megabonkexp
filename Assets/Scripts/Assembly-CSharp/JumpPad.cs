using Cpp2IlInjected;
using UnityEngine;

public class JumpPad : MonoBehaviour
{
	public float force;

	public Transform spring;

	public Transform direction;

	private float animationTime;

	private float animationScale;

	private float animationSpeed;

	public AudioSource audioSource;

	private Vector3 defaultScale;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2168846) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public Vector3 GetForce()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21688C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnTriggerEnter(Collider other)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x216898A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void AnimateSpring()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2168C66) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2168CFF) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public JumpPad()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2168E10) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

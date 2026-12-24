using Cpp2IlInjected;
using UnityEngine;

public class Boulder : MonoBehaviour
{
	public Rigidbody rb;

	private float defaultSize;

	public float frictionStrength;

	public AudioSource audio;

	private float minSpeedVolume;

	private float maxVolumeSpeed;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DD4AC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x22DD535) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.Rigidbody, actually {'this' (function parameter, type Boulder)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x22DD938) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

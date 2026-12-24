using Cpp2IlInjected;
using UnityEngine;

public class SilverFlying : MonoBehaviour
{
	private bool pickedUp;

	private Transform target;

	private float speed;

	private Vector3 randomDir;

	private float rndSpeed;

	private float rndMaxSpeed;

	private float rndTime;

	public void Set(Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303225) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303477) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2303829) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Pickup()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2303926) is corrupt (Mismatched instance parameter. Expecting an instance of AudioManager, actually {'this' (function parameter, type SilverFlying)}) and cannot be created as IL.");
	}

	public SilverFlying()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2303A00) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using Cpp2IlInjected;
using UnityEngine;

public class MoneyFlying : MonoBehaviour
{
	public static int maxMoneyObjects;

	public int value;

	private bool pickedUp;

	private Transform target;

	private float speed;

	public ParticleSystem ps;

	public Color colorTier1;

	public Color colorTier2;

	public Color colorTier3;

	private float currentSize;

	private Vector3 randomDir;

	private float rndSpeed;

	private float rndMaxSpeed;

	private float rndTime;

	private Vector3 lastPosition;

	public void Set(int value, Vector3 pos)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2302476) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void AddValue(int value)
	{
		RefreshVisuals();
	}

	private void RefreshVisuals()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x230270E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x230289D) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void FixedUpdate()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2302CCB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private float DistancePointToSegment(Vector3 p, Vector3 a, Vector3 b)
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x230304D) is corrupt (Return value has a type of System.Void*, expecting an object of type System.Single) and cannot be created as IL.");
	}

	private void Pickup()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23030C6) is corrupt (Mismatched instance parameter. Expecting an instance of AudioManager, actually {'this' (function parameter, type MoneyFlying)}) and cannot be created as IL.");
	}

	public MoneyFlying()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2303190) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

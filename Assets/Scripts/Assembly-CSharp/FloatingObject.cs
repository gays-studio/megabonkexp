using Cpp2IlInjected;
using UnityEngine;

public class FloatingObject : MonoBehaviour
{
	private Vector3 defaultPosition;

	public bool useMeTime;

	public float heightOffset;

	public float floatSpeed;

	public float rotationSpeed;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23543E6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2354436) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public FloatingObject()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23545E0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

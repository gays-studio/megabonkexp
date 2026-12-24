using Cpp2IlInjected;
using UnityEngine;

public class FloatingObject2 : MonoBehaviour
{
	private Vector3 defaultPosition;

	public float heightOffset;

	public float rotationSpeed;

	public int moveSpeed;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2354606) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x235463E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public FloatingObject2()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23547CE) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

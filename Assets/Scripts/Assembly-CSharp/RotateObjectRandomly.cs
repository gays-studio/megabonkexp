using Cpp2IlInjected;
using UnityEngine;

public class RotateObjectRandomly : MonoBehaviour
{
	public float minSpeed;

	public float maxSpeed;

	private float speed;

	private Vector3 rotation;

	private void Start()
	{
		FindNewRotation();
	}

	public void FindNewRotation()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2356959) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2356A6B) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

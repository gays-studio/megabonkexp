using Cpp2IlInjected;
using UnityEngine;

public class ObjectAnimation : MonoBehaviour
{
	public float scale;

	public float scaleSpeed;

	private Vector3 defaultScale;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23557C6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type MultiplyRegByFieldAction at (0x2355844) is corrupt (FieldRead was null) and cannot be created as IL.");
	}
}

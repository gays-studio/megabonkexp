using Cpp2IlInjected;
using UnityEngine;

public class LookAtPlayer : MonoBehaviour
{
	private float zoom;

	public Transform target;

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x21827E4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Zoom()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2182820) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public LookAtPlayer()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2182840) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

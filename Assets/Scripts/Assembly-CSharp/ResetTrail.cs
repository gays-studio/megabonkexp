using Cpp2IlInjected;
using UnityEngine;

public class ResetTrail : MonoBehaviour
{
	public TrailRenderer trailRenderer;

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2356746) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnValidate()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23567D2) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

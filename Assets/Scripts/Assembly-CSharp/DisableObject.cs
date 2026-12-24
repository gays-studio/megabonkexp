using Cpp2IlInjected;
using UnityEngine;

public class DisableObject : MonoBehaviour
{
	public float time;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23543A5) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private void DestroySelf()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23543B3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

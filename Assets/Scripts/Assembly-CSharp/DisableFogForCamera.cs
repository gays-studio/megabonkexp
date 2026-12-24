using Cpp2IlInjected;
using UnityEngine;

public class DisableFogForCamera : MonoBehaviour
{
	private bool originalFogState;

	private void OnPreRender()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2182066) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPostRender()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2182086) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}

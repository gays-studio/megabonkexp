using Cpp2IlInjected;
using UnityEngine;

public class PortalDemoUi : MonoBehaviour
{
	public void Open()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2387644) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDisable()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238768B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

using Cpp2IlInjected;
using UnityEngine;

public class FogOfWar : MonoBehaviour
{
	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2182495) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

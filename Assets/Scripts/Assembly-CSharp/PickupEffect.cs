using Cpp2IlInjected;
using UnityEngine;

public class PickupEffect : MonoBehaviour
{
	private float time;

	private void OnEnable()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2315017) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type PickupEffect)}) and cannot be created as IL.");
	}

	private void DisableSelf()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23150D4) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public PickupEffect()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23151A0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using UnityEngine;

public class DetectPickups : MonoBehaviour
{
	public SphereCollider collider;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167231) is corrupt (Mismatched instance parameter. Expecting an instance of GameManager, actually {'this' (function parameter, type DetectPickups)}) and cannot be created as IL.");
	}

	private void OnInventoryInit(PlayerInventory obj)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167466) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2167526) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnStatUpdated(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x21676B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateRadius()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2167426) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

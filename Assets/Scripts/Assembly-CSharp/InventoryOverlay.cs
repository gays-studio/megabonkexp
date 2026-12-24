using Cpp2IlInjected;
using UnityEngine;

public class InventoryOverlay : MonoBehaviour
{
	public GameObject[] windows;

	public UpgradeInventoryUI inventoryUi;

	private bool active;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238B3EF) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x238B56F) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnWindowOpened()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238B67C) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnWindowClosed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238B6EC) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x238B7A3) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}
}

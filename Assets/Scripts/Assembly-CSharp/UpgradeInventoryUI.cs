using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

public class UpgradeInventoryUI : MonoBehaviour
{
	public GameObject itemContainerPrefab;

	public Transform weaponParent;

	public Transform tomeParent;

	public Transform itemParent;

	public Transform banishedItemsParent;

	private List<InventoryItemPrefabUI> weaponContainers;

	private List<InventoryItemPrefabUI> tomeContainers;

	private List<InventoryItemPrefabUI> itemContainers;

	private List<InventoryItemPrefabUI> banishedItemContainers;

	private void OnEnable()
	{
		Refresh();
	}

	public void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2383C91) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Rebuild()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2384B43) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public UpgradeInventoryUI()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2384B9D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

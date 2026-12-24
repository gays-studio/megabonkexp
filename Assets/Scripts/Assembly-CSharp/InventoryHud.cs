using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts._Data.Tomes;
using Cpp2IlInjected;
using UnityEngine;

public class InventoryHud : MonoBehaviour
{
	public GameObject itemContainerPrefab;

	public Transform weaponParent;

	public Transform tomeParent;

	private List<InventoryItemPrefabUI> weaponContainers;

	private List<InventoryItemPrefabUI> tomeContainers;

	private void Start()
	{
		throw new AnalysisFailedException("An action of type FieldToLocalAction at (0x236C54D) is corrupt (FieldRead is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236CFDA) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnInventoryInit(PlayerInventory obj)
	{
		Refresh();
	}

	public void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x236C8CC) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnTomeAdded(ETome eTome, EStat obj)
	{
		Refresh();
	}

	private void OnWeaponAdded(WeaponBase obj)
	{
		Refresh();
	}

	public InventoryHud()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x236D76D) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

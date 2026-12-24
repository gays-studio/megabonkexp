using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI;
using Assets.Scripts._Data.Tomes;
using UnityEngine;

public class InventoryHud : MonoBehaviour
{
	public GameObject itemContainerPrefab;

	public Transform weaponParent;

	public Transform tomeParent;

	private List<InventoryItemPrefabUI> weaponContainers = new List<InventoryItemPrefabUI>();

	private List<InventoryItemPrefabUI> tomeContainers = new List<InventoryItemPrefabUI>();

	private void Start()
	{
		Refresh();
		WeaponInventory.A_WeaponAdded += OnWeaponAdded;
		TomeInventory.A_TomeUpgrade += OnTomeAdded;
		MyPlayer.A_PlayerInventoryInitialized += OnInventoryInit;
	}

	private void OnDestroy()
	{
		WeaponInventory.A_WeaponAdded -= OnWeaponAdded;
		TomeInventory.A_TomeUpgrade -= OnTomeAdded;
		MyPlayer.A_PlayerInventoryInitialized -= OnInventoryInit;
	}

	private void OnInventoryInit(PlayerInventory obj)
	{
		Refresh();
	}

	public void Refresh()
	{
		if (MyPlayer.Instance == null || MyPlayer.Instance.inventory == null)
		{
			return;
		}
		List<ETome> list = MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys.ToList();
		List<WeaponBase> list2 = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
		int num = Mathf.Max(InventoryUtility.GetNumAvailableWeaponSlots(), list2.Count);
		int num2 = Mathf.Max(InventoryUtility.GetNumAvailableTomeSlots(), list.Count);
		int num3 = Mathf.Max(InventoryUtility.GetNumMaxWeaponSlots(), list2.Count);
		int num4 = Mathf.Max(InventoryUtility.GetNumMaxTomeSlots(), list.Count);
		for (int i = 0; i < num3; i++)
		{
			if (i >= weaponContainers.Count)
			{
				InventoryItemPrefabUI component = UnityEngine.Object.Instantiate(itemContainerPrefab, weaponParent).GetComponent<InventoryItemPrefabUI>();
				weaponContainers.Add(component);
			}
			weaponContainers[i].gameObject.SetActive(true);
			if (i >= num)
			{
				weaponContainers[i].gameObject.SetActive(false);
			}
			else if (i < list2.Count)
			{
				weaponContainers[i].SetItem(list2[i].weaponData);
			}
			else
			{
				weaponContainers[i].SetItem(null);
			}
		}
		for (int j = 0; j < num4; j++)
		{
			if (j >= tomeContainers.Count)
			{
				InventoryItemPrefabUI component2 = UnityEngine.Object.Instantiate(itemContainerPrefab, tomeParent).GetComponent<InventoryItemPrefabUI>();
				tomeContainers.Add(component2);
			}
			tomeContainers[j].gameObject.SetActive(true);
			if (j >= num2)
			{
				tomeContainers[j].gameObject.SetActive(false);
			}
			else if (j < list.Count)
			{
				TomeData tome = DataManager.Instance.GetTome(list[j]);
				tomeContainers[j].SetItem(tome);
			}
			else
			{
				tomeContainers[j].SetItem(null);
			}
		}
		UiUtility.RebuildUi(base.transform);
	}

	private void OnTomeAdded(ETome eTome, EStat obj)
	{
		Refresh();
	}

	private void OnWeaponAdded(WeaponBase obj)
	{
		Refresh();
	}
}

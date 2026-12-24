using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.UI;
using Assets.Scripts._Data.Tomes;
using UnityEngine;

public class UpgradeInventoryUI : MonoBehaviour
{
	public GameObject itemContainerPrefab;

	public Transform weaponParent;

	public Transform tomeParent;

	public Transform itemParent;

	public Transform banishedItemsParent;

	private List<InventoryItemPrefabUI> weaponContainers = new List<InventoryItemPrefabUI>();

	private List<InventoryItemPrefabUI> tomeContainers = new List<InventoryItemPrefabUI>();

	private List<InventoryItemPrefabUI> itemContainers = new List<InventoryItemPrefabUI>();

	private List<InventoryItemPrefabUI> banishedItemContainers = new List<InventoryItemPrefabUI>();

	private void OnEnable()
	{
		Refresh();
	}

	public void Refresh()
	{
		List<ETome> list = MyPlayer.Instance.inventory.tomeInventory.tomeLevels.Keys.ToList();
		List<WeaponBase> list2 = MyPlayer.Instance.inventory.weaponInventory.weapons.Values.ToList();
		List<EItem> list3 = MyPlayer.Instance.inventory.itemInventory.items.Keys.ToList();
		int num = Mathf.Max(InventoryUtility.GetNumAvailableWeaponSlots(), list2.Count);
		int num2 = Mathf.Max(InventoryUtility.GetNumAvailableTomeSlots(), list.Count);
		for (int i = 0; i < InventoryUtility.GetNumMaxWeaponSlots(); i++)
		{
			if (i >= weaponContainers.Count)
			{
				InventoryItemPrefabUI component = UnityEngine.Object.Instantiate(itemContainerPrefab, weaponParent).GetComponent<InventoryItemPrefabUI>();
				weaponContainers.Add(component);
			}
			weaponContainers[i].gameObject.SetActive(value: true);
			if (i >= num)
			{
				weaponContainers[i].SetUnavailable();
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
		for (int j = 0; j < InventoryUtility.GetNumMaxTomeSlots(); j++)
		{
			if (j >= tomeContainers.Count)
			{
				InventoryItemPrefabUI component2 = UnityEngine.Object.Instantiate(itemContainerPrefab, tomeParent).GetComponent<InventoryItemPrefabUI>();
				tomeContainers.Add(component2);
			}
			tomeContainers[j].gameObject.SetActive(value: true);
			if (j >= num2)
			{
				tomeContainers[j].SetUnavailable();
			}
			else if (j < list.Count)
			{
				tomeContainers[j].SetItem(DataManager.Instance.GetTome(list[j]));
			}
			else
			{
				tomeContainers[j].SetItem(null);
			}
		}
		foreach (InventoryItemPrefabUI itemContainer in itemContainers)
		{
			itemContainer.gameObject.SetActive(value: false);
		}
		for (int k = 0; k < list3.Count; k++)
		{
			if (k >= itemContainers.Count)
			{
				InventoryItemPrefabUI component3 = UnityEngine.Object.Instantiate(itemContainerPrefab, itemParent).GetComponent<InventoryItemPrefabUI>();
				itemContainers.Add(component3);
			}
			itemContainers[k].gameObject.SetActive(value: true);
			itemContainers[k].SetItem(list3[k]);
		}
		if (banishedItemsParent != null)
		{
			if (RunUnlockables.banishedItems != null && RunUnlockables.banishedItems.Count > 0)
			{
				banishedItemsParent.gameObject.SetActive(value: true);
				foreach (InventoryItemPrefabUI banishedItemContainer in banishedItemContainers)
				{
					banishedItemContainer.gameObject.SetActive(value: false);
				}
				int num3 = 0;
				foreach (ItemData banishedItem in RunUnlockables.banishedItems)
				{
					if (num3 >= banishedItemContainers.Count)
					{
						InventoryItemPrefabUI component4 = UnityEngine.Object.Instantiate(itemContainerPrefab, banishedItemsParent).GetComponent<InventoryItemPrefabUI>();
						banishedItemContainers.Add(component4);
					}
					banishedItemContainers[num3].gameObject.SetActive(value: true);
					banishedItemContainers[num3].SetItem(banishedItem);
					banishedItemContainers[num3].SetBanished();
					num3++;
				}
			}
			else
			{
				banishedItemsParent.gameObject.SetActive(value: false);
			}
		}
		UiUtility.RebuildUi(base.transform);
		Invoke("Rebuild", 0.01f);
	}

	private void Rebuild()
	{
		UiUtility.RebuildUi(base.transform);
	}
}

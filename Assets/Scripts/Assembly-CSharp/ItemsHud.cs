using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using UnityEngine;

public class ItemsHud : MonoBehaviour
{
	public GameObject prefab;

	private Dictionary<EItem, ItemsHudElementPrefab> itemToPrefab = new Dictionary<EItem, ItemsHudElementPrefab>();

	private void Start()
	{
		if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null)
		{
			foreach (EItem key in MyPlayer.Instance.inventory.itemInventory.items.Keys)
			{
				OnItemAdded(key);
			}
		}
		ItemInventory.A_ItemAdded += OnItemAdded;
		ItemInventory.A_ItemRemoved += OnItemRemoved;
	}

	private void OnDestroy()
	{
		ItemInventory.A_ItemAdded -= OnItemAdded;
		ItemInventory.A_ItemRemoved -= OnItemRemoved;
	}

	private void OnItemAdded(EItem item)
	{
		if (!itemToPrefab.ContainsKey(item))
		{
			ItemsHudElementPrefab component = UnityEngine.Object.Instantiate(prefab, prefab.transform.parent).GetComponent<ItemsHudElementPrefab>();
			component.gameObject.SetActive(value: true);
			itemToPrefab.Add(item, component);
			component.Set(DataManager.Instance.GetItem(item));
		}
		itemToPrefab[item].SetAmount(MyPlayer.Instance.inventory.itemInventory.GetAmount(item));
	}

	private void OnItemRemoved(EItem item, bool showEffect)
	{
		if (itemToPrefab.ContainsKey(item))
		{
			int amount = MyPlayer.Instance.inventory.itemInventory.GetAmount(item);
			ItemsHudElementPrefab itemsHudElementPrefab = itemToPrefab[item];
			if (amount <= 0)
			{
				itemToPrefab.Remove(item);
				UnityEngine.Object.Destroy(itemsHudElementPrefab.gameObject);
			}
			else
			{
				itemsHudElementPrefab.SetAmount(MyPlayer.Instance.inventory.itemInventory.GetAmount(item));
			}
		}
	}
}

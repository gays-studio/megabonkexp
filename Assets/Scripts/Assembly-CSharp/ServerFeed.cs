using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using UnityEngine;

public class ServerFeed : MonoBehaviour
{
	public GameObject serverFeedPrefab;

	public Transform content;

	private int numMaxPrefabs = 13;

	private readonly List<ServerFeedPrefab> activePrefabs = new List<ServerFeedPrefab>();

	private void Awake()
	{
		ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Combine(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
	}

	private void OnDestroy()
	{
		ItemInventory.A_ItemAdded = (Action<EItem>)Delegate.Remove(ItemInventory.A_ItemAdded, new Action<EItem>(OnItemAdded));
	}

	public void SetFeed(string text, float duration, Texture icon = null)
	{
		ServerFeedPrefab serverFeedPrefab;
		if (activePrefabs.Count < numMaxPrefabs)
		{
			serverFeedPrefab = UnityEngine.Object.Instantiate(this.serverFeedPrefab, content).GetComponent<ServerFeedPrefab>();
			activePrefabs.Add(serverFeedPrefab);
		}
		else
		{
			serverFeedPrefab = activePrefabs[0];
			activePrefabs.RemoveAt(0);
			activePrefabs.Add(serverFeedPrefab);
			serverFeedPrefab.transform.SetAsLastSibling();
			serverFeedPrefab.StopAllCoroutines();
		}
		serverFeedPrefab.SetFeed(text, duration, TimeoutPrefab, icon);
	}

	private void TimeoutPrefab(ServerFeedPrefab prefab)
	{
	}

	private void OnItemAdded(EItem eItem)
	{
		if (SaveManager.Instance.config.cfGameSettings.show_item_feed != 0)
		{
			ItemData item = DataManager.Instance.GetItem(eItem);
			SetFeed("+1 " + item.GetName(), 5f, item.GetIcon());
		}
	}
}

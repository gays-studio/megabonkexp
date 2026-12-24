using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.InGame.Rewards;
using TMPro;
using UnityEngine;

public class MicrowaveUi : BaseEncounterWindow
{
	public GameObject itemPrefab;

	private List<MicrowaveItemButton> itemPrefabs;

	public TextMeshProUGUI t_price;

	public override void Open(EEncounter encounterType)
	{
		base.gameObject.SetActive(value: true);
		EItemRarity rarity = InteractableMicrowave.currentlyInteracting.rarity;
		if (itemPrefabs == null)
		{
			itemPrefabs = new List<MicrowaveItemButton>();
			itemPrefabs.Add(itemPrefab.GetComponent<MicrowaveItemButton>());
		}
		List<EItem> list = new List<EItem>();
		foreach (EItem key in MyPlayer.Instance.inventory.itemInventory.items.Keys)
		{
			if (DataManager.Instance.GetItem(key).rarity == rarity)
			{
				list.Add(key);
			}
		}
		foreach (MicrowaveItemButton itemPrefab in itemPrefabs)
		{
			itemPrefab.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (itemPrefabs.Count <= i)
			{
				MicrowaveItemButton component = UnityEngine.Object.Instantiate(this.itemPrefab, this.itemPrefab.transform.parent).GetComponent<MicrowaveItemButton>();
				itemPrefabs.Add(component);
			}
			itemPrefabs[i].gameObject.SetActive(value: true);
			itemPrefabs[i].Set(this, list[i]);
		}
		t_price.text = $"<size=110%><sprite name=gold></size> {InteractableMicrowave.currentlyInteracting.GetPrice()}";
	}

	private void Update()
	{
		if (base.gameObject.activeInHierarchy && MyInputManager.GetButtonDown(MyInputManager.UICancel))
		{
			CloseScreen();
		}
	}

	public void SelectUpgrade(EItem eItem)
	{
		InteractableMicrowave.currentlyInteracting.UseMicrowave(eItem);
		CloseScreen();
	}

	public void CloseScreen()
	{
		UiManager.Instance.encounterWindows.RewardFinished();
	}

	public override void OnClose()
	{
		base.gameObject.SetActive(value: false);
	}

	public override void ChooseOffer(int index)
	{
	}
}

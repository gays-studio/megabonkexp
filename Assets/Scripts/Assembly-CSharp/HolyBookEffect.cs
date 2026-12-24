using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using UnityEngine;

public class HolyBookEffect : MonoBehaviour
{
	public EffectPlayer effectPlayer;

	private void Awake()
	{
		ItemHolyBook.A_OnUse = (Action<float>)Delegate.Combine(ItemHolyBook.A_OnUse, new Action<float>(OnUse));
		ItemBase.A_ItemAdded = (Action<ItemBase>)Delegate.Combine(ItemBase.A_ItemAdded, new Action<ItemBase>(Refresh));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Combine(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventory));
	}

	private void OnDestroy()
	{
		ItemHolyBook.A_OnUse = (Action<float>)Delegate.Remove(ItemHolyBook.A_OnUse, new Action<float>(OnUse));
		ItemBase.A_ItemAdded = (Action<ItemBase>)Delegate.Remove(ItemBase.A_ItemAdded, new Action<ItemBase>(Refresh));
		MyPlayer.A_PlayerInventoryInitialized = (Action<PlayerInventory>)Delegate.Remove(MyPlayer.A_PlayerInventoryInitialized, new Action<PlayerInventory>(OnInventory));
	}

	private void Start()
	{
		Refresh(null);
	}

	private void OnInventory(PlayerInventory inv)
	{
		Refresh(null);
	}

	private void Refresh(ItemBase obj)
	{
		if (MyPlayer.Instance != null && MyPlayer.Instance.inventory != null && MyPlayer.Instance.inventory.itemInventory != null)
		{
			bool active = MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.HolyBook) > 0;
			effectPlayer.gameObject.SetActive(active);
		}
	}

	public void OnUse(float radius)
	{
		effectPlayer.transform.localScale = Vector3.one * radius;
		effectPlayer.Play();
	}
}

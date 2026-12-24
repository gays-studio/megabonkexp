using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Utility;
using UnityEngine;

public class HealingZone : MonoBehaviour
{
	private float healInterval = 0.5f;

	private float nextHealTime;

	private float radius;

	private float healPerInterval;

	private float defaultHealingPerInterval = 1f;

	private void Awake()
	{
		ItemInventory.A_ItemAdded += OnItemChanged;
		ItemInventory.A_ItemRemoved += OnItemChanged;
	}

	private void OnDestroy()
	{
		ItemInventory.A_ItemAdded -= OnItemChanged;
		ItemInventory.A_ItemRemoved -= OnItemChanged;
	}

	private void Start()
	{
		RefreshStats();
		if (Physics.Raycast(base.transform.position + Vector3.up, Vector3.down, out var hitInfo, 2f, GameManager.Instance.whatIsGround))
		{
			base.transform.rotation = Quaternion.FromToRotation(base.transform.up, hitInfo.normal) * base.transform.rotation;
		}
	}

	private void FixedUpdate()
	{
		if (!(MyTime.time < nextHealTime))
		{
			nextHealTime = MyTime.time + healInterval;
			if (!(Vector3.Distance(MyPlayer.Instance.transform.position, base.transform.position) > radius))
			{
				MyPlayer.Instance.inventory.playerHealth.Heal(healPerInterval, allowOverheal: true);
			}
		}
	}

	private void OnItemChanged(EItem item)
	{
		if (item == EItem.Beacon)
		{
			RefreshStats();
		}
	}

	private void OnItemChanged(EItem arg1, bool arg2)
	{
		if (arg1 == EItem.Beacon)
		{
			RefreshStats();
		}
	}

	private void RefreshStats()
	{
		if (MyPlayer.Instance.inventory.itemInventory.GetAmount(EItem.Beacon) <= 0)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		radius = 5f;
		healPerInterval = 1f;
		if (MyPlayer.Instance.inventory.itemInventory.GetItem(EItem.Beacon) is ItemBeacon itemBeacon)
		{
			radius = itemBeacon.GetRadius();
			healPerInterval = itemBeacon.GetHealingPerInterval();
		}
		base.transform.localScale = Vector3.one * radius;
	}

	private float GetRadius()
	{
		return radius;
	}

	private float GetHealAmount()
	{
		return healPerInterval;
	}
}

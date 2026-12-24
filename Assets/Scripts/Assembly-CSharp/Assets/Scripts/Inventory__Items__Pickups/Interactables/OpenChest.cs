using System;
using Assets.Scripts.Utility;
using UnityEngine;

namespace Assets.Scripts.Inventory__Items__Pickups.Interactables
{
	public class OpenChest : MonoBehaviour
	{
		public EChest chestType;

		private float delay;

		private float readyForPickupTime;

		private bool pickedup;

		public static Action A_Open;

		private void Awake()
		{
			readyForPickupTime = MyTime.time + delay;
		}

		private void OnTriggerStay(Collider other)
		{
			if (CanPickup() && other.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				if (SaveManager.Instance.config.cfGameSettings.skip_chest_animation == 1)
				{
					ChestUtility.OpenChestNoAnimation(chestType);
				}
				else
				{
					UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(chestType));
				}
				base.gameObject.SetActive(false);
				A_Open?.Invoke();
			}
		}

		private bool CanPickup()
		{
			if (pickedup)
			{
				return false;
			}
			return MyTime.time > readyForPickupTime;
		}

		public OpenChest()
		{
			delay = 0.6f;
		}
	}
}

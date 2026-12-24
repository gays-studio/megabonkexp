using System;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.GoldAndMoney;
using Assets.Scripts.Inventory__Items__Pickups.Interactables;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Items.ItemImplementations;
using Assets.Scripts.Saves___Serialization.Progression.Challenges;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;
using Utility;

namespace Assets.Scripts.Inventory__Items__Pickups.Chests
{
	public class InteractableChest : BaseInteractable
	{
		public EChest chestType;

		private float rotation;

		public Transform icon;

		public static Action A_ChestBought;

		public static Action A_ChestOpened;

		private bool opening;

		private bool isHoveringAndCantAfford;

		public bool isInCrypt;

		public bool isShownInDebug;

		public static string debugName;

		public static string debugNameCrypt;

		private void Awake()
		{
			ChestWindowUi.A_Close += OnChestWindowClose;
		}

		private new void OnDestroy()
		{
			base.OnDestroy();
			ChestWindowUi.A_Close -= OnChestWindowClose;
		}

		private new void Start()
		{
			base.Start();
			if (ChallengesTracker.HasChallengeModifier("no_items"))
			{
				base.gameObject.SetActive(false);
			}
			if (chestType != EChest.FreeCrypt)
			{
				base.transform.Rotate(new Vector3(0f, 0f, UnityEngine.Random.Range(0, 360)));
				base.transform.Rotate(new Vector3(UnityEngine.Random.Range(0f - rotation, rotation), UnityEngine.Random.Range(0f - rotation, rotation), UnityEngine.Random.Range(0f - rotation, rotation)));
				icon.transform.rotation = Quaternion.LookRotation(Vector3.up);
			}
		}

		public override bool Interact()
		{
			if (!CanAfford())
			{
				AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), new Vector3((float)UnityEngine.Device.Screen.width * 0.55f, (float)UnityEngine.Device.Screen.height * 0.55f, 0f), MyColorUtility.interactDisabledOutlineColor, 0.75f);
				return false;
			}
			opening = true;
			OpenChestImplementation();
			if (chestType != EChest.Free && chestType != EChest.FreeCrypt)
			{
				A_ChestBought?.Invoke();
			}
			A_ChestOpened?.Invoke();
			return true;
		}

		private void OpenChestImplementation()
		{
			if (SaveManager.Instance.config.cfGameSettings.skip_chest_animation == 1)
			{
				ChestUtility.OpenChestNoAnimation(chestType);
				OnChestWindowClose();
			}
			else
			{
				UiManager.Instance.encounterWindows.AddEncounter(ChestUtility.ChestTypeToEncounter(chestType));
			}
		}

		private void OnChestWindowClose()
		{
			if (!opening)
			{
				return;
			}
			if (MyPlayer.Instance.inventory.itemInventory.items.ContainsKey(EItem.Key))
			{
				float chance = ((ItemKey)MyPlayer.Instance.inventory.itemInventory.items[EItem.Key]).GetChance();
				if (MyRandom.random.NextDouble() < (double)chance)
				{
					UnityEngine.Object.Instantiate(EffectManager.Instance.wuiFreeChest, base.transform.position + Vector3.up * 1.5f, Quaternion.identity);
					UnityEngine.Object.Destroy(base.gameObject);
					return;
				}
			}
			MyPlayer.Instance.inventory.ChangeGold(-GetPrice());
			if (chestType != EChest.Free && chestType != EChest.FreeCrypt)
			{
				MoneyUtility.IncreaseChestPrice();
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		public override string GetInteractString()
		{
			bool flag = CanAfford();
			int price = GetPrice();
			if (flag)
			{
				return string.Format("{0}<sprite name=gold></color>", price);
			}
			return string.Format("<color=red>{0}<sprite name=gold></color>", price);
		}

		private void FixedUpdate()
		{
			if (!((UnityEngine.Object)detectInteractables == null))
			{
				if (!CanAfford())
				{
					isHoveringAndCantAfford = true;
				}
				if (isHoveringAndCantAfford && CanAfford())
				{
					isHoveringAndCantAfford = false;
					RefreshInteractable();
				}
			}
		}

		public override Color GetColor()
		{
			if (!CanAfford())
			{
				return MyColorUtility.interactDisabledOutlineColor;
			}
			return MyColorUtility.interactOutlineColor;
		}

		private int GetPrice()
		{
			if (chestType == EChest.Free || chestType == EChest.FreeCrypt)
			{
				return 0;
			}
			return MoneyUtility.GetChestPrice();
		}

		private bool CanAfford()
		{
			return MyPlayer.Instance.inventory.gold >= (float)GetPrice();
		}

		public override bool ShowInDebug()
		{
			return isShownInDebug;
		}

		public override string GetDebugName()
		{
			if (!isInCrypt)
			{
				return debugName;
			}
			return debugNameCrypt;
		}

		private void OnDisable()
		{
			if (ShowInDebug() && !opening)
			{
				BaseInteractable.A_DebugDisable?.Invoke(GetDebugName());
			}
		}

		public override bool CanInteract()
		{
			if (ChallengesTracker.HasChallengeModifier("no_items"))
			{
				return false;
			}
			return base.CanInteract();
		}

		public InteractableChest()
		{
			rotation = 10f;
			isShownInDebug = true;
		}

		static InteractableChest()
		{
			debugName = "Chests";
			debugNameCrypt = "Crypt Chests";
		}
	}
}

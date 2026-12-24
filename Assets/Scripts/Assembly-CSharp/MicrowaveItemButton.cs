using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.UI.Localization;
using UnityEngine;
using UnityEngine.UI;

public class MicrowaveItemButton : MyButton
{
	public RawImage icon;

	private MicrowaveUi microwaveUi;

	private ItemData itemData;

	public void Set(MicrowaveUi microwaveUi, EItem eItem)
	{
		this.microwaveUi = microwaveUi;
		itemData = DataManager.Instance.GetItem(eItem);
		icon.texture = itemData.icon;
	}

	public void SelectUpgrade()
	{
		if (itemData.maxAmount > 0 && MyPlayer.Instance.inventory.itemInventory.GetAmount(itemData.eItem) >= itemData.maxAmount)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("maxAmount", itemData.maxAmount.ToString());
			dictionary.Add("itemName", itemData.GetName());
			string localizedString = LocalizationUtility.GetLocalizedString("PopupText", "MICROWAVE_MAX_ITEMS", dictionary);
			AlwaysUi.Instance.UiTextPopup.SetText(localizedString, base.transform.position, Color.red);
		}
		else
		{
			microwaveUi.SelectUpgrade(itemData.eItem);
		}
	}

	public override void StartHover()
	{
		isHovering = true;
	}

	public override void StopHover()
	{
		isHovering = false;
	}

	protected override void OnClick()
	{
	}
}

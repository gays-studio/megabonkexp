using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemPrefabUI : MonoBehaviour
{
	public RawImage icon;

	public TextMeshProUGUI t_level;

	public GameObject lockedOverlay;

	public ToolTipObject toolTipObject;

	private UnlockableBase item;

	public GameObject banishedIcon;

	private void Awake()
	{
		WeaponInventory.A_WeaponToggled += OnWeaponToggled;
	}

	private void OnDestroy()
	{
		WeaponInventory.A_WeaponToggled -= OnWeaponToggled;
	}

	private void OnWeaponToggled(WeaponBase weaponBase)
	{
		if (!(weaponBase.weaponData != item))
		{
			RefreshEnabled(weaponBase.enabled);
		}
	}

	public void SetBanished()
	{
		t_level.text = string.Empty;
		banishedIcon.SetActive(true);
		icon.color = Color.gray;
	}

	public void SetItem(UnlockableBase item)
	{
		this.item = item;
		lockedOverlay.SetActive(false);
		if (banishedIcon != null)
		{
			banishedIcon.SetActive(false);
		}
		icon.enabled = true;
		icon.color = Color.white;
		if (item == null)
		{
			icon.enabled = false;
			t_level.text = "";
			return;
		}
		icon.enabled = true;
		icon.texture = item.GetIcon();
		int level = GetLevel(item);
		if (level >= 100)
		{
			t_level.text = $"{level}";
		}
		else
		{
			Dictionary<string, string> smartStrings = new Dictionary<string, string> { { "level", GetLevel(item).ToString() } };
			t_level.text = LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", smartStrings);
		}
		if (toolTipObject != null)
		{
			toolTipObject.text = "<size=120%>" + item.GetName() + ":</size> " + item.GetDescription();
		}
		if (item is WeaponData weaponData)
		{
			bool isEnabled = !MyPlayer.Instance.inventory.weaponInventory.weapons.ContainsKey(weaponData.eWeapon) || MyPlayer.Instance.inventory.weaponInventory.weapons[weaponData.eWeapon].enabled;
			RefreshEnabled(isEnabled);
		}
	}

	private void RefreshEnabled(bool isEnabled)
	{
		if (toolTipObject != null)
		{
			toolTipObject.text = "<size=120%>" + item.GetName() + ":</size> " + item.GetDescription();
			if (!isEnabled)
			{
				toolTipObject.text += " (Disabled)";
			}
		}
		if (isEnabled)
		{
			icon.color = Color.white;
		}
		else
		{
			icon.color = Color.black;
		}
	}

	public void SetItem(EItem eItem)
	{
		ItemData item = DataManager.Instance.GetItem(eItem);
		if (item == null)
		{
			icon.enabled = false;
			t_level.text = "";
			return;
		}
		icon.enabled = true;
		icon.texture = item.GetIcon();
		int level = GetLevel(item);
		if (level <= 0)
		{
			t_level.text = "";
		}
		else
		{
			t_level.text = "x" + level;
		}
		if (toolTipObject != null)
		{
			toolTipObject.text = "<size=120%>" + item.GetName() + ":</size> " + item.GetDescription();
		}
	}

	private int GetLevel(UnlockableBase item)
	{
		if (item == null)
		{
			return 1;
		}
		if (item is WeaponData weaponData)
		{
			return weaponData.GetLevel();
		}
		if (item is TomeData tomeData)
		{
			return tomeData.GetLevel();
		}
		if (item is ItemData itemData)
		{
			return MyPlayer.Instance.inventory.itemInventory.GetAmount(itemData.eItem);
		}
		return 1;
	}

	public void SetUnavailable()
	{
		lockedOverlay.SetActive(true);
		icon.enabled = false;
		t_level.text = "";
	}
}

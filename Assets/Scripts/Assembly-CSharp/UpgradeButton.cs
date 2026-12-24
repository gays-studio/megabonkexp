using System.Collections.Generic;
using Assets.Scripts._Data;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButton : MyButton
{
	public RawImage icon;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_level;

	public TextMeshProUGUI t_rarity;

	public RawImage iconBorder;

	public RawImage iconBackground;

	public Image background;

	public Image backgroundOverlay;

	public GameObject banishOverlay;

	private IUpgradable upgradable;

	private List<StatModifier> upgradeOffer;

	public UpgradePicker upgradePicker;

	public TomeSynergiesUi tomeSynergiesUi;

	private bool isItem;

	private ItemData itemData;

	private ERarity rarity;

	private int price;

	private bool canAfford;

	public GameObject overlayCantAfford;

	public void SetUpgrade(IUpgradable upgradable)
	{
		isItem = false;
		StopHover();
		upgradeOffer = null;
		this.upgradable = upgradable;
		int level = upgradable.GetLevel();
		rarity = ERarity.New;
		if (level > 0)
		{
			rarity = Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck));
			upgradeOffer = upgradable.GetUpgradeOffer(rarity);
		}
		else
		{
			upgradeOffer = upgradable.GetUpgradeOffer(ERarity.Common);
		}
		Color color = MyColorUtility.RarityToColor(rarity);
		t_rarity.color = color;
		iconBorder.color = color;
		iconBackground.color = color;
		background.color = MyColorUtility.GetRarityColorBackground(rarity);
		t_rarity.text = rarity.ToString();
		t_name.text = upgradable.GetName();
		t_description.text = upgradable.GetUpgradeDescription(upgradable.GetLevel(), upgradeOffer, rarity);
		if (level > 0)
		{
			t_level.text = $"LVL {upgradable.GetLevel()}";
		}
		else
		{
			t_level.text = "NEW";
		}
		if (upgradable.GetIcon() != null)
		{
			icon.texture = upgradable.GetIcon();
		}
		GetComponent<Button>().interactable = false;
		Invoke("EnableButton", 0.5f);
	}

	public void SetItem(ItemData itemData)
	{
		price = 0;
		canAfford = true;
		this.itemData = itemData;
		isItem = true;
		StopHover();
		Color color = itemData.GetColor();
		t_rarity.color = color;
		iconBorder.color = color;
		iconBackground.color = color;
		background.color = MyColorUtility.GetRarityColorBackground(itemData.rarity);
		t_rarity.text = itemData.rarity.ToString();
		t_name.text = itemData.GetName();
		t_description.text = itemData.GetShortDescription();
		t_level.text = "";
		icon.texture = itemData.GetIcon();
		GetComponent<Button>().interactable = false;
		Invoke("EnableButton", 0.5f);
	}

	public void SetItemPriced(ItemData itemData, int price)
	{
		canAfford = true;
		SetItem(itemData);
		this.price = price;
		canAfford = MyPlayer.Instance.inventory.gold >= (float)price;
		overlayCantAfford.SetActive(!canAfford);
		t_level.text = $"<color=white><sprite name=gold> {price:N0}";
	}

	private void EnableButton()
	{
		GetComponent<Button>().interactable = true;
	}

	public void SelectUpgrade()
	{
		if (Time.time < upgradePicker.banishCooldownOverAtTime)
		{
			return;
		}
		if (isItem)
		{
			if (!canAfford)
			{
				AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), base.transform.position, Color.red);
				return;
			}
			upgradePicker.SelectItem(itemData);
			if (price > 0)
			{
				MyPlayer.Instance.inventory.ChangeGold(-price);
			}
		}
		else
		{
			upgradePicker.SelectUpgrade(upgradable, upgradeOffer, this, rarity);
		}
	}

	public override void StartHover()
	{
		banishOverlay.SetActive(upgradePicker.banishMode);
		isHovering = true;
		backgroundOverlay.enabled = true;
	}

	public override void StopHover()
	{
		isHovering = false;
		backgroundOverlay.enabled = false;
		banishOverlay.SetActive(value: false);
	}

	protected override void OnClick()
	{
	}
}

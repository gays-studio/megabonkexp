using System;
using System.Collections.Generic;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory.Stats;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts.Utility;
using Assets.Scripts._Data;
using UnityEngine;

public class UpgradePicker : MonoBehaviour
{
	public UpgradeButton[] buttons;

	public LevelupScreen levelupScreen;

	private int numUpgrades;

	public TabsExplicitNavigation tabsExplicitNavigation;

	private EEncounter encounterType;

	public GameObject window;

	private float openedAtTime;

	public static Action A_ShadyGuyDone;

	private int moaiLuckMode;

	public GameObject banisModeOverlay;

	public float banishCooldownOverAtTime;

	public bool banishMode { get; private set; }

	public void ShuffleUpgrades(EEncounter encounterType)
	{
		banishCooldownOverAtTime = 0f;
		openedAtTime = Time.time;
		this.encounterType = encounterType;
		numUpgrades = 0;
		UpgradeButton[] array = buttons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(false);
		}
		switch (encounterType)
		{
		case EEncounter.Levelup:
		{
			List<IUpgradable> randomUpgrades = InventoryUtility.GetRandomUpgrades();
			for (int l = 0; l < randomUpgrades.Count; l++)
			{
				buttons[l].gameObject.SetActive(true);
				buttons[l].SetUpgrade(randomUpgrades[l]);
				numUpgrades++;
			}
			break;
		}
		case EEncounter.Moai:
		{
			List<ItemData> randomItemsMoai = InventoryUtility.GetRandomItemsMoai(moaiLuckMode);
			if (randomItemsMoai == null || randomItemsMoai.Count == 0)
			{
				levelupScreen.CloseLevelupScreen();
				return;
			}
			for (int k = 0; k < randomItemsMoai.Count; k++)
			{
				buttons[k].gameObject.SetActive(true);
				buttons[k].SetItem(randomItemsMoai[k]);
				numUpgrades++;
			}
			break;
		}
		case EEncounter.ShadyGuy:
		{
			List<ItemData> items = InteractableShadyGuy.currentlyInteracting.items;
			List<int> prices = InteractableShadyGuy.currentlyInteracting.prices;
			for (int j = 0; j < items.Count; j++)
			{
				buttons[j].gameObject.SetActive(true);
				buttons[j].SetItemPriced(items[j], prices[j]);
				numUpgrades++;
			}
			break;
		}
		}
		tabsExplicitNavigation.Refresh();
	}

	public void SetMoaiLuck(int luckMode)
	{
		moaiLuckMode = luckMode;
	}

	private void KeyboardInput()
	{
		if (!window.activeInHierarchy || (double)openedAtTime + 0.15 > (double)Time.time || SaveManager.Instance.config.cfControlSettings.select_upgrades_with_number_keys != 1)
		{
			return;
		}
		int num = -1;
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			num = 0;
		}
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			num = 1;
		}
		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			num = 2;
		}
		if (Input.GetKeyDown(KeyCode.Alpha4))
		{
			num = 3;
		}
		if (Input.GetKeyDown(KeyCode.Alpha5))
		{
			num = 4;
		}
		if (num != -1 && num < buttons.Length && buttons[num].gameObject.activeSelf)
		{
			buttons[num].SelectUpgrade();
		}
	}

	public void SelectUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, UpgradeButton btn, ERarity rarity)
	{
		if (banishMode)
		{
			if (upgradable.GetLevel() > 0)
			{
				StopBanishMode();
				AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_BANISH"), btn.transform.position, Color.white);
				return;
			}
			RunUnlockables.BanishUpgradable((UnlockableBase)upgradable);
			btn.gameObject.SetActive(false);
			Banish();
			EffectManager.Instance.BanishItem((UnlockableBase)upgradable);
		}
		else
		{
			MyPlayer.Instance.inventory.AddUpgrade(upgradable, upgradeOffer, rarity);
			levelupScreen.CloseLevelupScreen();
		}
	}

	public static void AutoSelectUpgrade()
	{
		List<IUpgradable> randomUpgrades = InventoryUtility.GetRandomUpgrades();
		if (randomUpgrades.Count == 0)
		{
			return;
		}
		IUpgradable upgradable = randomUpgrades[0];
		List<StatModifier> upgradeOffer = upgradable.GetUpgradeOffer(ERarity.Common);
		List<ERarity> list = new List<ERarity>();
		ERarity eRarity = ERarity.New;
		foreach (IUpgradable item in randomUpgrades)
		{
			ERarity eRarity2;
			List<StatModifier> upgradeOffer2;
			if (item.GetLevel() <= 0)
			{
				upgradeOffer2 = item.GetUpgradeOffer(ERarity.Common);
				eRarity2 = ERarity.New;
			}
			else
			{
				eRarity2 = Rarity.GetUpgradeOfferRarity(PlayerStats.GetStat(EStat.Luck));
				upgradeOffer2 = item.GetUpgradeOffer(eRarity2);
			}
			if (eRarity2 > eRarity)
			{
				upgradeOffer = upgradeOffer2;
				upgradable = item;
			}
			if (eRarity2 >= eRarity)
			{
				eRarity = eRarity2;
			}
			list.Add(eRarity2);
		}
		MyPlayer.Instance.inventory.AddUpgrade(upgradable, upgradeOffer, eRarity);
		UiManager.Instance.feed.SetFeed("<color=#" + MyColorUtility.ColorToHex(MyColorUtility.RarityToColor(eRarity)) + ">" + upgradable.GetName() + "+</color>", 3f, upgradable.GetIcon());
	}

	public void SelectItem(ItemData itemData)
	{
		if (banishMode)
		{
			RunUnlockables.BanishItem(itemData);
			Banish();
			EffectManager.Instance.BanishItem(itemData);
			return;
		}
		MyPlayer.Instance.inventory.itemInventory.AddItem(itemData.eItem);
		if (encounterType == EEncounter.ShadyGuy)
		{
			A_ShadyGuyDone?.Invoke();
		}
		levelupScreen.CloseLevelupScreen();
	}

	public int GetNumUpgrades()
	{
		return numUpgrades;
	}

	public void StartBanishMode()
	{
		banisModeOverlay.SetActive(true);
		banishMode = true;
	}

	private void Banish()
	{
		levelupScreen.Banish();
	}

	public void StopBanishMode()
	{
		banishCooldownOverAtTime = Time.time + 0.5f;
		banisModeOverlay.SetActive(false);
		banishMode = false;
		UpgradeButton[] array = buttons;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].banishOverlay.SetActive(false);
		}
	}

	private void Update()
	{
		KeyboardInput();
		if (banishMode && MyInputManager.GetButtonDown(MyInputManager.UICancel))
		{
			StopBanishMode();
		}
	}
}

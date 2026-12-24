using System.Collections.Generic;
using Assets.Scripts._Data.Tomes;
using Assets.Scripts.Actors.Player;
using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Inventory__Items__Pickups.Weapons;
using Assets.Scripts.Saves___Serialization.Progression.Stats;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeathStatsUi : MonoBehaviour
{
	public TextMeshProUGUI t_stats;

	public TextMeshProUGUI t_gold;

	public TextMeshProUGUI t_unlocks;

	public TextMeshProUGUI t_silver;

	public TextMeshProUGUI t_characterName;

	public RawImage i_character;

	public Transform weaponsParent;

	public Transform tomesParent;

	public Transform itemsParent;

	public GameObject inventoryItemPrefab;

	private void Start()
	{
		string text = $"{Mathf.FloorToInt(MyTime.runTimer / 60f)}:{Mathf.FloorToInt(MyTime.runTimer % 60f):00}";
		t_stats.text = string.Format("{0}: {1:N0}\n", LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_KILLS"), RunStats.GetStat(EMyStat.kills)) + LocalizationUtility.GetLocalizedString("Game_RoundOver", "SUMMARY_TIME") + ": " + text + "\n" + LocalizationUtility.GetLocalizedString("Game_HUD", "LEVEL", new Dictionary<string, string> { { "level", MyPlayer.Instance.inventory.GetCharacterLevel().ToString() } }) + "\n";
		t_silver.text = $"<sprite name=\"silver\"> +{RunStats.GetStat(EMyStat.silverEarned)} {LocalizationUtility.GetLocalizedString("Other", "SILVER")}!";
		t_gold.text = $"<sprite name=\"gold\"> +{RunStats.GetStat(EMyStat.goldEarned)} {LocalizationUtility.GetLocalizedString("Other", "GOLD")}!";
		t_unlocks.text = $"<sprite name=\"unlock\" tint> {RunStats.achievements.Count} {LocalizationUtility.GetLocalizedString("Main Menu", "UNLOCKS")}!";
		CharacterData characterData = MyPlayer.Instance.inventory.characterData;
		i_character.texture = characterData.GetIcon();
		t_characterName.text = characterData.GetName();
		ShowInventory();
		if (RunStats.achievements.Count <= 0)
		{
			t_unlocks.text = "";
		}
	}

	private void ShowInventory()
	{
		Dictionary<EWeapon, WeaponBase>.ValueCollection values = MyPlayer.Instance.inventory.weaponInventory.weapons.Values;
		Dictionary<ETome, int> tomeLevels = MyPlayer.Instance.inventory.tomeInventory.tomeLevels;
		Dictionary<EItem, ItemBase> items = MyPlayer.Instance.inventory.itemInventory.items;
		foreach (WeaponBase item in values)
		{
			InventoryItemPrefabUI component = UnityEngine.Object.Instantiate(inventoryItemPrefab, weaponsParent).GetComponent<InventoryItemPrefabUI>();
			component.gameObject.SetActive(value: true);
			component.SetItem(item.weaponData);
		}
		foreach (KeyValuePair<ETome, int> item2 in tomeLevels)
		{
			InventoryItemPrefabUI component2 = UnityEngine.Object.Instantiate(inventoryItemPrefab, tomesParent).GetComponent<InventoryItemPrefabUI>();
			component2.gameObject.SetActive(value: true);
			component2.SetItem(DataManager.Instance.GetTome(item2.Key));
		}
		if (tomeLevels.Count <= 0)
		{
			tomesParent.gameObject.SetActive(value: false);
		}
		foreach (KeyValuePair<EItem, ItemBase> item3 in items)
		{
			InventoryItemPrefabUI component3 = UnityEngine.Object.Instantiate(inventoryItemPrefab, itemsParent).GetComponent<InventoryItemPrefabUI>();
			component3.gameObject.SetActive(value: true);
			component3.SetItem(item3.Key);
		}
	}
}

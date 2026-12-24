using System;
using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.UI.Mouse;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class UnlocksExtraInformation : MonoBehaviour
{
	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_info;

	public TextMeshProUGUI t_infoNumbers;

	public LocalizedString titleStringWeapons;

	public LocalizedString titleStringCharacters;

	private PlayerInventory dummyInventory;

	public void TrySetInfo(UnlockableBase unlockable)
	{
		base.gameObject.SetActive(value: true);
		if (unlockable == null)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		t_infoNumbers.gameObject.SetActive(value: false);
		if (unlockable is WeaponData infoWeapon)
		{
			SetInfoWeapon(infoWeapon);
		}
		else if (unlockable is CharacterData characterInformation)
		{
			SetCharacterInformation(characterInformation);
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void SetInfoWeapon(WeaponData weaponData)
	{
		string text = string.Empty;
		List<string> list = new List<string>();
		list.Add(LocalizationUtility.GetStatName(EStat.AttackSpeed));
		foreach (StatModifier upgradeModifier in weaponData.upgradeData.upgradeModifiers)
		{
			list.Add(LocalizationUtility.GetStatName(upgradeModifier.stat));
		}
		list.Sort((string a, string b) => string.Compare(a, b, StringComparison.Ordinal));
		foreach (string item in list)
		{
			text = text + "- " + item + "\n";
		}
		t_title.text = titleStringWeapons.GetLocalizedString();
		t_info.text = text;
	}

	public void SetCharacterInformation(CharacterData characterData)
	{
		t_infoNumbers.gameObject.SetActive(value: true);
		t_info.text = string.Empty;
		t_infoNumbers.text = string.Empty;
		if (dummyInventory != null)
		{
			dummyInventory.Cleanup();
			dummyInventory = null;
		}
		dummyInventory = new PlayerInventory(characterData, ignoreShopItems: true);
		List<EStat> list = new List<EStat>
		{
			EStat.MaxHealth,
			EStat.MoveSpeedMultiplier,
			EStat.JumpHeight,
			EStat.PickupRange
		};
		List<EStat> list2 = new List<EStat>();
		List<EStat> list3 = new List<EStat>();
		foreach (StatModifier statModifier in characterData.statModifiers)
		{
			if (ChallengesUi.IsNegativeModifier(statModifier))
			{
				list2.Add(statModifier.stat);
			}
			else
			{
				list3.Add(statModifier.stat);
			}
			if (!list.Contains(statModifier.stat))
			{
				list.Add(statModifier.stat);
			}
		}
		if (list.Contains(EStat.FallDamageReduction))
		{
			list.Remove(EStat.FallDamageReduction);
		}
		foreach (EStat stat in list)
		{
			float baseValue = PlayerStatsNew.GetBaseValue(stat);
			float rawStat = dummyInventory.playerStats.GetRawStat(stat);
			string tooltipString = Tooltip.GetTooltipString(stat, "#FFFFFF");
			string text = StatsUi.FormatStat(stat, rawStat) ?? "";
			if (rawStat - baseValue != 0f)
			{
				string text2 = MyColorUtility.positiveColorString;
				if (list2.Contains(stat))
				{
					text2 = MyColorUtility.negativeColorString;
				}
				StatModifier statModifier2 = characterData.statModifiers.Find((StatModifier x) => x.stat == stat);
				text = text + " <color=" + text2 + ">(" + StatUtility.EncapsulateNumber(StatUtility.GetModificationString(statModifier2.modifyType, statModifier2.stat, statModifier2.modification, addOneToMultiplication: false), text2) + ")</color>";
			}
			t_title.text = titleStringCharacters.GetLocalizedString();
			t_info.text = t_info.text + tooltipString + ": \n";
			t_infoNumbers.text = t_infoNumbers.text + text + "\n";
		}
	}

	private void OnDestroy()
	{
		dummyInventory?.Cleanup();
		dummyInventory = null;
	}
}

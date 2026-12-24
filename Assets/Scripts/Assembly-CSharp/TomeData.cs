using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Inventory__Items__Pickups.Upgrades;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts._Data;
using Assets.Scripts._Data.Tomes;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Tome", order = 1)]
public class TomeData : UnlockableBase, IUpgradable
{
	public ETome eTome;

	[TextArea]
	public string description;

	public StatModifier statModifier;

	public Texture icon;

	public UpgradeData upgradeData;

	[Header("Unlocks")]
	public MyAchievement AchievementRequirement;

	public string GetUpgradeDescription(int level, List<StatModifier> upgradeOffer, ERarity rarity)
	{
		if (eTome == ETome.Balance)
		{
			return TomeUtility.GetUpgradeDescription(this, rarity);
		}
		if (eTome == ETome.Chaos || eTome == ETome.Gambler || eTome == ETome.Hoarder)
		{
			return GetDescription();
		}
		if (level <= 0)
		{
			return StatUtility.GetUpgradeDescriptionTomeModifier(statModifier, this);
		}
		return StatUtility.GetUpgradeDescriptionTome(upgradeOffer, this);
	}

	public override string GetDescription()
	{
		if (eTome == ETome.Balance)
		{
			return TomeUtility.GetUpgradeDescription(this, ERarity.New);
		}
		if (eTome == ETome.Chaos || eTome == ETome.Gambler || eTome == ETome.Hoarder)
		{
			return localizedDescription.GetLocalizedString();
		}
		return "+" + LocalizationUtility.GetStatName(statModifier.stat) + " - " + LocalizationUtility.GetStatDesc(statModifier.stat);
	}

	public override Texture GetIcon()
	{
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return AchievementRequirement;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		return null;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "TOME_BOOK", "Tome");
	}

	public override string GetInternalName()
	{
		return eTome.ToString();
	}

	public int GetLevel()
	{
		return GameManager.Instance.GetPlayerInventory().tomeInventory.GetTomeLevel(eTome);
	}

	public int GetMaxLevel()
	{
		return InventoryUtility.GetTomeMaxLevel();
	}

	public List<StatModifier> GetUpgradeOffer(ERarity rarity)
	{
		if (eTome == ETome.Balance)
		{
			return new List<StatModifier>();
		}
		if (rarity == ERarity.New)
		{
			return new List<StatModifier> { statModifier };
		}
		StatModifier item = new StatModifier
		{
			stat = statModifier.stat,
			modification = StatUtility.GetRarityValue(statModifier.modification, rarity),
			modifyType = statModifier.modifyType
		};
		return new List<StatModifier> { item };
	}
}

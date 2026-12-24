using Assets.Scripts.Inventory__Items__Pickups.Items;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Item", order = 1)]
public class ItemData : UnlockableBase
{
	public bool inItemPool = true;

	public EItem eItem;

	public Texture icon;

	public EItemRarity rarity;

	public MyAchievement unlockRequirement;

	public int maxAmount;

	public int maxAmountPerRun;

	public int itemTickPriority;

	private ItemBase dummyItem;

	public override string GetName()
	{
		return localizedName.GetLocalizedString();
	}

	public override string GetDescription()
	{
		return dummyItem.GetDescription(localizedDescription);
	}

	public string GetShortDescription()
	{
		return GetDescription();
	}

	public ItemBase GetDummyItem()
	{
		if (dummyItem == null)
		{
			dummyItem = ItemFactory.CreateItem(eItem, null);
		}
		return dummyItem;
	}

	public override Texture GetIcon()
	{
		return icon;
	}

	public override MyAchievement GetUnlockRequirement()
	{
		return unlockRequirement;
	}

	public override UnlockableBase GetUnlockableRequirement()
	{
		return null;
	}

	public override string GetUnlockableTypeDisplayString()
	{
		return LocalizationUtility.GetLocalizedString("Unlockables", "ITEM", "Item");
	}

	public override string GetInternalName()
	{
		return eItem.ToString();
	}

	public Color GetColor()
	{
		return MyColorUtility.GetItemRarityColor(rarity);
	}

	public override int CompareTo(UnlockableBase other)
	{
		ItemData itemData = other as ItemData;
		int num = rarity.CompareTo(itemData.rarity);
		if (num == 0)
		{
			return GetPrice().CompareTo(other.GetPrice());
		}
		return num;
	}
}

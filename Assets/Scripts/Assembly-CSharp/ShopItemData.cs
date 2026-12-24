using Assets.Scripts._Data.ShopItems;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using UnityEngine;

[CreateAssetMenu(menuName = "Me/Shop Item", order = 1)]
public class ShopItemData : UnlockableBase
{
	public EShopItem eShopItem;

	public Texture icon;

	public int maxLevel;

	public MyAchievement unlockRequirement;

	public bool canRefund;

	public float value;

	public int sortingOrder;

	[Header("Price Settings")]
	public int linearIncrease;

	public float exponentialMultiplier;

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
		return LocalizationUtility.GetLocalizedString("Unlockables", "SHOP_ITEM");
	}

	public override string GetInternalName()
	{
		return eShopItem.ToString();
	}

	private int GetLevelPrice(int level)
	{
		int num = price;
		if (level == 0)
		{
			return num;
		}
		return Mathf.RoundToInt((float)num * Mathf.Pow(exponentialMultiplier, level)) + linearIncrease * level;
	}

	public override int GetPrice()
	{
		return GetLevelPrice(GetLevel());
	}

	public int GetRefundPrice()
	{
		return GetLevelPrice(GetLevel() - 1);
	}

	public int GetLevel()
	{
		return SaveManager.Instance.progression.shopItems[eShopItem];
	}

	public bool IsMaxLevel()
	{
		return GetLevel() >= GetMaxLevel();
	}

	public new bool CanBuy()
	{
		if (IsMaxLevel())
		{
			return false;
		}
		return SaveManager.Instance.progression.silver >= GetPrice();
	}

	public bool CanRefund()
	{
		if (canRefund)
		{
			return GetLevel() > 0;
		}
		return false;
	}

	public int GetMaxLevel()
	{
		if (eShopItem == EShopItem.Tomes)
		{
			int num = 0;
			if (MyAchievements.IsUnlockedInternalNameAch("a_tomeSlots"))
			{
				num++;
			}
			if (MyAchievements.IsUnlockedInternalNameAch("a_tomeSlots2"))
			{
				num++;
			}
			return num;
		}
		if (eShopItem == EShopItem.Weapons)
		{
			int num2 = 0;
			if (MyAchievements.IsUnlockedInternalNameAch("a_weaponSlots"))
			{
				num2++;
			}
			if (MyAchievements.IsUnlockedInternalNameAch("a_weaponSlots2"))
			{
				num2++;
			}
			return num2;
		}
		return maxLevel;
	}

	public override int CompareTo(UnlockableBase other)
	{
		ShopItemData shopItemData = other as ShopItemData;
		if (shopItemData != null)
		{
			int num = sortingOrder.CompareTo(shopItemData.sortingOrder);
			if (num != 0)
			{
				return num;
			}
		}
		return GetPrice().CompareTo(other.GetPrice());
	}

	public ShopItemData()
	{
		maxLevel = 5;
		canRefund = true;
		exponentialMultiplier = 1f;
	}
}

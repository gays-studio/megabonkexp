using System;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;
using UnityEngine.UI;

public class ShopContainer : MonoBehaviour
{
	public RawImage icon;

	public Transform levelsParent;

	public GameObject backgroundLocked;

	public GameObject backgroundUnlocked;

	public GameObject alert;

	public ShopItemData data { get; private set; }

	private void Awake()
	{
		ShopWindow.A_LevelChanged = (Action<ShopContainer>)Delegate.Combine(ShopWindow.A_LevelChanged, new Action<ShopContainer>(OnShopItemLevelChanged));
		MyButtonShop.A_Select = (Action<ShopContainer>)Delegate.Combine(MyButtonShop.A_Select, new Action<ShopContainer>(OnButtonSelect));
	}

	private void OnButtonSelect(ShopContainer shopBtn)
	{
		if (!(shopBtn != this))
		{
			ShopItemData shopItemData = shopBtn.data;
			if (SaveManager.Instance?.progression?.newShopItems != null && shopItemData != null && SaveManager.Instance.progression.newShopItems.Contains(shopItemData.GetInternalName()))
			{
				SaveManager.Instance.progression.newShopItems.Remove(shopItemData.GetInternalName());
				alert.SetActive(false);
			}
		}
	}

	private void OnDestroy()
	{
		ShopWindow.A_LevelChanged = (Action<ShopContainer>)Delegate.Remove(ShopWindow.A_LevelChanged, new Action<ShopContainer>(OnShopItemLevelChanged));
	}

	public void Set(ShopItemData shopItemData)
	{
		data = shopItemData;
		icon.texture = shopItemData.icon;
		bool flag = MyAchievements.IsUnlocked(data, out var _);
		if (!flag)
		{
			icon.color = Color.black;
		}
		else
		{
			icon.color = Color.white;
		}
		backgroundLocked.gameObject.SetActive(!flag);
		backgroundUnlocked.gameObject.SetActive(flag);
		if (alert != null && SaveManager.Instance.progression.newShopItems.Contains(data.GetInternalName()))
		{
			alert.SetActive(true);
		}
		else if (alert != null)
		{
			alert.SetActive(false);
		}
		RefreshLevel(flag);
	}

	private void Update()
	{
	}

	private void RefreshLevel(bool isUnlocked)
	{
		if (levelsParent == null)
		{
			return;
		}
		for (int i = 0; i < levelsParent.childCount; i++)
		{
			bool active = i < data.GetMaxLevel();
			levelsParent.GetChild(i).gameObject.SetActive(active);
			bool active2 = data.GetLevel() > i;
			levelsParent.GetChild(i).GetChild(0).gameObject.SetActive(active2);
			if (!isUnlocked)
			{
				levelsParent.GetChild(i).gameObject.SetActive(false);
			}
		}
	}

	private void OnShopItemLevelChanged(ShopContainer shopContainer)
	{
		if (shopContainer.data == data)
		{
			bool isUnlocked = MyAchievements.IsUnlocked(shopContainer.data, out var _);
			RefreshLevel(isUnlocked);
		}
	}
}

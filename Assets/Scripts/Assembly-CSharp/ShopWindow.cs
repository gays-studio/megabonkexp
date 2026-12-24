using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopWindow : MonoBehaviour
{
	public GameObject shopContainerPrefab;

	public Transform contentParent;

	public TabGridNavigation navigation;

	public Button btnBack;

	public ShopFooter shopFooter;

	public MyButtonNormal btnBuy;

	public MyButtonNormal btnRefund;

	public TextMeshProUGUI t_buy;

	public TextMeshProUGUI t_refund;

	private List<ShopContainer> shopContainers;

	public static Action<ShopContainer> A_LevelChanged;

	public ShopContainer currentContainer { get; private set; }

	private void Awake()
	{
		MyButtonShop.A_Select += OnShopSelect;
		MyButtonShop.A_Clicked += OnShopClicked;
	}

	private void OnDestroy()
	{
		MyButtonShop.A_Clicked -= OnShopClicked;
		MyButtonShop.A_Select -= OnShopSelect;
	}

	private void Start()
	{
		List<ShopItemData> list = DataManager.Instance.shopItems.Values.ToList();
		list.Sort();
		shopContainers = new List<ShopContainer>();
		shopContainers.Add(shopContainerPrefab.GetComponent<ShopContainer>());
		for (int i = 0; i < list.Count - 1; i++)
		{
			shopContainers.Add(UnityEngine.Object.Instantiate(shopContainerPrefab, contentParent).GetComponent<ShopContainer>());
		}
		int num = 0;
		foreach (ShopItemData item in list)
		{
			shopContainers[num++].Set(item);
		}
		navigation.Set(btnBack);
		SaveManager.Instance.progression.menuMeta.hasVisitedShop = true;
	}

	public void Buy()
	{
		ShopItemData data = currentContainer.data;
		if (data.IsMaxLevel())
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "SHOP_ITEM_MAX_LEVEL"), btnBuy.transform.position, Color.red);
			return;
		}
		if (!data.CanBuy())
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD_SILVER"), btnBuy.transform.position, Color.red);
			return;
		}
		if (SaveManager.Instance.progression.PurchaseShopItem(data))
		{
			AudioManager.Instance.purchaseSfx.Play();
		}
		RefreshPrices();
		A_LevelChanged?.Invoke(currentContainer);
	}

	public void Refund()
	{
		ShopItemData data = currentContainer.data;
		if (!data.CanRefund())
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "SHOP_CANT_REFUND"), btnRefund.transform.position, Color.red);
			return;
		}
		if (SaveManager.Instance.progression.RefundShopItem(data))
		{
			AudioManager.Instance.purchaseSfx.Play();
		}
		RefreshPrices();
		A_LevelChanged?.Invoke(currentContainer);
	}

	private void RefreshPrices()
	{
		if (currentContainer.data.IsMaxLevel())
		{
			t_buy.text = "";
			btnBuy.SetDisabledOverlayButKeepInteractable(enabled: true);
		}
		else
		{
			t_buy.text = $"<sprite name=silver> {currentContainer.data.GetPrice()}";
			btnBuy.SetDisabledOverlayButKeepInteractable(enabled: false);
		}
		if (currentContainer.data.CanRefund())
		{
			t_refund.text = $"<sprite name=silver> {currentContainer.data.GetRefundPrice()}";
			btnRefund.SetDisabledOverlayButKeepInteractable(enabled: false);
		}
		else
		{
			t_refund.text = "";
			btnRefund.SetDisabledOverlayButKeepInteractable(enabled: true);
		}
	}

	private void OnShopClicked(ShopContainer shopContainerClicked)
	{
		if (!(shopContainerClicked == null) && !(shopContainerClicked.data == null) && MyAchievements.IsUnlocked(shopContainerClicked.data, out var _))
		{
			if (!shopContainerClicked.data.IsMaxLevel())
			{
				ButtonManager.ForceHoverButton(btnBuy);
			}
			else if (shopContainerClicked.data.CanRefund())
			{
				ButtonManager.ForceHoverButton(btnRefund);
			}
		}
	}

	public void OnShopSelect(ShopContainer shopContainerClicked)
	{
		shopFooter.Set(shopContainerClicked);
		currentContainer = shopContainerClicked;
		RefreshPrices();
		btnRefund.gameObject.SetActive(shopContainerClicked.data.canRefund);
	}
}

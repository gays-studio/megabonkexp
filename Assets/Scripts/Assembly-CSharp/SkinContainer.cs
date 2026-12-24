using System;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkinContainer : MyButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public RawImage skinIcon;

	public GameObject locked;

	public GameObject notSelectedOverlay;

	public GameObject purchaseOverlay;

	public TextMeshProUGUI t_price;

	public SkinData skin;

	public static Action<SkinContainer> A_Hover;

	public static Action<SkinContainer> A_HoverMouse;

	public static Action<SkinContainer> A_HoverMouseExit;

	public static Action<SkinData> A_Purchased;

	public void SetSkin(SkinData skin)
	{
		this.skin = skin;
		if (MyAchievements.IsUnlocked(skin, out var _))
		{
			skinIcon.gameObject.SetActive(true);
			locked.SetActive(false);
			skinIcon.texture = skin.icon;
			purchaseOverlay.SetActive(!MyAchievements.IsPurchased(skin));
			t_price.text = $"<sprite name=silver> {skin.GetPrice()}";
		}
		else
		{
			skinIcon.gameObject.SetActive(false);
			locked.SetActive(true);
			purchaseOverlay.SetActive(false);
		}
	}

	public void SetSelected(bool isSelected)
	{
		notSelectedOverlay.gameObject.SetActive(!isSelected);
	}

	public override void StartHover()
	{
		TooltipHoverEnter();
		if (!IsLocked())
		{
			A_Hover?.Invoke(this);
		}
	}

	private bool IsLocked()
	{
		return locked.activeInHierarchy;
	}

	private bool NeedPurchase()
	{
		return !MyAchievements.IsPurchased(skin);
	}

	public ECharacter GetCharacter()
	{
		return skin.character;
	}

	public override void StopHover()
	{
		TooltipHoverExit();
	}

	private void OnDisable()
	{
		TooltipHoverExit();
	}

	protected override void OnClick()
	{
		if (!NeedPurchase() || !MyAchievements.IsUnlocked(skin, out var _))
		{
			return;
		}
		int price = skin.GetPrice();
		if (SaveManager.Instance.progression.silver < price)
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD"), base.transform.position, MyColorUtility.interactDisabledOutlineColor);
			return;
		}
		string header = "Skin";
		string content = $"Purchase skin for <sprite name=silver> {price}?";
		AlwaysUi.Instance.dynamicWindows.NewWindowPrompt(header, content, delegate
		{
			SaveManager.Instance.progression.PurchaseUnlockable(skin);
			purchaseOverlay.SetActive(false);
			A_Purchased?.Invoke(skin);
			A_Hover?.Invoke(this);
		});
	}

	private void TooltipHoverEnter()
	{
		string tip = (IsLocked() ? skin.GetUnlockRequirement().GetUnlockRequirement() : skin.GetName());
		ToolTip.Instance.SetTip(tip, GetComponent<RectTransform>());
	}

	private void TooltipHoverExit()
	{
		ToolTip.Instance.HideTip();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		A_HoverMouse?.Invoke(this);
		TooltipHoverEnter();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		A_HoverMouseExit?.Invoke(this);
		TooltipHoverExit();
	}
}

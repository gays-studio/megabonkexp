using System;
using System.Collections.Generic;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using Assets.Scripts.UI.Localization;
using TMPro;
using UnityEngine;

public class UnlocksFooter : MonoBehaviour
{
	public TextMeshProUGUI t_unlockName;

	public TextMeshProUGUI t_unlockDescription;

	public UnlockContainer unlockContainer;

	public MyButton buyButton;

	public RequirementPrefab[] reqContainers;

	public RequirementsContainer requirementsContainer;

	public GameObject buyContainer;

	public TextMeshProUGUI t_buyPrice;

	public TextMeshProUGUI t_suggestedBy;

	public UnlocksExtraInformation extraInformation;

	public ButtonNavigationSelectionOnly tabNavigation;

	public static Action<UnlockableBase> A_Purchased;

	private UnlockContainer lastSelected;

	private Vector2 reqContainerPosDefault = new Vector2(662f, -100f);

	private Vector2 reqContainerPosSmall = new Vector2(563f, -100f);

	private Vector2 reqContainerScaleDefault = new Vector2(1000f, 77f);

	private Vector2 reqContainerScaleSmall = new Vector2(800f, 77f);

	public Window parentWindow;

	private void Awake()
	{
		SetEmpty();
		UnlockContainer.A_Selected += OnUnlockSelected;
		MyButtonUnlock.A_Clicked += OnUnlockClicked;
		tabNavigation.A_ButtonSelected += OnTabChanged;
	}

	private void OnDestroy()
	{
		UnlockContainer.A_Selected -= OnUnlockSelected;
		MyButtonUnlock.A_Clicked -= OnUnlockClicked;
		tabNavigation.A_ButtonSelected += OnTabChanged;
	}

	private void OnTabChanged(int index)
	{
		SetEmpty();
	}

	private void SetEmpty()
	{
		t_unlockName.text = "";
		t_unlockDescription.text = "";
		t_suggestedBy.text = "";
		unlockContainer.SetEmpty();
		buyContainer.SetActive(false);
		requirementsContainer.gameObject.SetActive(false);
		extraInformation.gameObject.SetActive(false);
	}

	private void OnUnlockSelected(UnlockContainer container)
	{
		lastSelected = container;
		if (!(container.unlockable == unlockContainer.unlockable))
		{
			Refresh(container);
		}
	}

	private void Refresh(UnlockContainer container)
	{
		extraInformation.gameObject.SetActive(false);
		requirementsContainer.gameObject.SetActive(true);
		unlockContainer.Set(container.unlockable);
		t_suggestedBy.text = string.Empty;
		if (container.unlockable == null || !container.unlockable.isEnabled)
		{
			t_unlockDescription.gameObject.SetActive(true);
			t_unlockName.gameObject.SetActive(true);
			t_unlockName.text = "???";
			t_unlockDescription.text = "";
			t_suggestedBy.text = "";
			buyContainer.SetActive(false);
			requirementsContainer.gameObject.SetActive(false);
			extraInformation.gameObject.SetActive(false);
			return;
		}
		buyButton.gameObject.SetActive(true);
		for (int i = 0; i < reqContainers.Length; i++)
		{
			reqContainers[i].gameObject.SetActive(false);
		}
		buyContainer.SetActive(container.isUnlocked && !container.isPurchased);
		t_unlockName.text = container.unlockable.GetName();
		if (!container.isUnlocked)
		{
			t_unlockDescription.gameObject.SetActive(false);
			requirementsContainer.Set(container.unlockable);
			RectTransform component = requirementsContainer.GetComponent<RectTransform>();
			component.anchoredPosition = reqContainerPosDefault;
			component.sizeDelta = reqContainerScaleDefault;
		}
		else if (!container.isPurchased)
		{
			t_buyPrice.text = "<sprite name=silver> " + container.unlockable.GetPrice();
			t_unlockDescription.gameObject.SetActive(false);
			requirementsContainer.gameObject.SetActive(true);
			requirementsContainer.Set(container.unlockable);
			requirementsContainer.HideBar();
			RectTransform component2 = requirementsContainer.GetComponent<RectTransform>();
			component2.anchoredPosition = reqContainerPosSmall;
			component2.sizeDelta = reqContainerScaleSmall;
		}
		else
		{
			t_unlockDescription.gameObject.SetActive(true);
			t_unlockDescription.text = container.unlockable.GetDescription();
			if (!string.IsNullOrEmpty(container.unlockable.author))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("author", container.unlockable.author);
				t_suggestedBy.text = LocalizationUtility.GetLocalizedString("Unlockables", "SUGGESTED_BY", dictionary);
			}
			extraInformation.TrySetInfo(container.unlockable);
		}
	}

	private void OnUnlockClicked(UnlockContainer container)
	{
		if (buyButton.gameObject.activeInHierarchy)
		{
			ButtonManager.ForceHoverButton(buyButton);
		}
	}

	public void TryBuyUnlockable()
	{
		UnlockableBase unlockable = lastSelected.unlockable;
		if (!unlockable.CanBuy())
		{
			AlwaysUi.Instance.UiTextPopup.SetText(LocalizationUtility.GetLocalizedString("PopupText", "CANT_AFFORD_SILVER"), buyButton.transform.position, Color.red);
		}
		else if (SaveManager.Instance.progression.PurchaseUnlockable(unlockable))
		{
			parentWindow.FindAllButtonsInWindow();
			ButtonManager.ForceHoverButton(lastSelected.GetComponent<MyButton>());
			buyContainer.SetActive(false);
			Refresh(unlockContainer);
			foreach (CharacterData item in DataManager.Instance.unsortedCharacterData)
			{
				if (item.isEnabled && item.weapon == unlockable && item.achievementRequirement.IsCompleted())
				{
					SaveManager.Instance.progression.newUnlockables.Add(item.GetInternalName());
				}
			}
			A_Purchased?.Invoke(unlockable);
		}
	}
}

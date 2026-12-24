using System;
using System.Collections.Generic;
using Assets.Scripts.Saves___Serialization.Progression.Unlocks;
using UnityEngine;
using UnityEngine.UI;

public class SkinSelection : MonoBehaviour
{
	public GameObject skinContainerPrefab;

	private List<SkinContainer> containers;

	public MyButton b_confirm;

	private List<SkinData> skins;

	private int currentlySelected;

	private SkinContainer previousSelected;

	public static Action<SkinContainer> A_ForceSkinDisplay;

	private SkinContainer lastSelectedSkinContainer;

	private void Awake()
	{
		SkinContainer.A_Hover += OnSkinHover;
		SkinContainer.A_HoverMouse += OnSkinHoverMouse;
		SkinContainer.A_HoverMouseExit += OnSkinHoverMouseExit;
	}

	private void OnDestroy()
	{
		SkinContainer.A_Hover -= OnSkinHover;
		SkinContainer.A_HoverMouse -= OnSkinHoverMouse;
		SkinContainer.A_HoverMouseExit -= OnSkinHoverMouseExit;
	}

	private void Start()
	{
	}

	private void OnSkinHover(SkinContainer skinContainer)
	{
		lastSelectedSkinContainer = skinContainer;
		for (int i = 0; i < containers.Count; i++)
		{
			if (containers[i] == skinContainer)
			{
				SetCurrentlySelected(i, skinContainer.skin.character);
				break;
			}
		}
		SetConfirmButtonNav();
	}

	private void OnSkinHoverMouse(SkinContainer skinContainer)
	{
	}

	private void OnSkinHoverMouseExit(SkinContainer skinContainer)
	{
		OnSkinHover(lastSelectedSkinContainer);
	}

	private void SetCurrentlySelected(int index, ECharacter character)
	{
		bool num = MyAchievements.IsPurchased(containers[index].skin);
		currentlySelected = index;
		if (num)
		{
			SaveManager.Instance.config.preferences.characterSkins[character] = currentlySelected;
		}
		previousSelected?.SetSelected(false);
		containers[index].SetSelected(true);
		previousSelected = containers[index];
		lastSelectedSkinContainer = containers[index];
		A_ForceSkinDisplay?.Invoke(lastSelectedSkinContainer);
	}

	public void DisableNavigation()
	{
	}

	public void CreateNavigation(Button backButton)
	{
		for (int i = 0; i < skins.Count; i++)
		{
			Button button = containers[i].GetButton();
			Navigation navigation = new Navigation
			{
				mode = Navigation.Mode.Explicit
			};
			if (i > 0)
			{
				navigation.selectOnLeft = containers[i - 1].GetButton();
			}
			else
			{
				navigation.selectOnLeft = backButton;
			}
			if (i < containers.Count - 1)
			{
				navigation.selectOnRight = containers[i + 1].GetButton();
			}
			navigation.selectOnDown = b_confirm.GetButton();
			button.navigation = navigation;
		}
		SetConfirmButtonNav();
	}

	public void EnableNavigation(Button backButton)
	{
		CreateNavigation(backButton);
	}

	private void SetConfirmButtonNav()
	{
		Navigation navigation = b_confirm.GetButton().navigation;
		navigation.mode = Navigation.Mode.Explicit;
		navigation.selectOnUp = containers[currentlySelected].GetButton();
		b_confirm.GetButton().navigation = navigation;
	}

	public void SetCharacter(MyButtonCharacter charButton)
	{
		ECharacter eCharacter = charButton.characterData.eCharacter;
		skins = DataManager.Instance.GetSkins(eCharacter);
		skins.Sort((SkinData a, SkinData b) => a.CompareTo(b));
		if (containers == null)
		{
			containers = new List<SkinContainer>();
			containers.Add(skinContainerPrefab.GetComponent<SkinContainer>());
		}
		int num = skins.Count - containers.Count;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(skinContainerPrefab, skinContainerPrefab.transform.parent);
			containers.Add(gameObject.GetComponent<SkinContainer>());
		}
		for (int j = 0; j < containers.Count; j++)
		{
			if (j < skins.Count)
			{
				containers[j].gameObject.SetActive(true);
				containers[j].SetSelected(false);
				containers[j].SetSkin(skins[j]);
			}
			else
			{
				containers[j].gameObject.SetActive(false);
			}
		}
		int num2 = SaveManager.Instance.config.preferences.characterSkins[eCharacter];
		if (!MyAchievements.IsPurchased(containers[num2].skin))
		{
			num2 = 0;
		}
		SetCurrentlySelected(num2, eCharacter);
		CreateNavigation(charButton.GetButton());
	}

	public void SetNotUnlocked()
	{
		if (containers == null)
		{
			return;
		}
		foreach (SkinContainer container in containers)
		{
			container.gameObject.SetActive(false);
		}
	}
}

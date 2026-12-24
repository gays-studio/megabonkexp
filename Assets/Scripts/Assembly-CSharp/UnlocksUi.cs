using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Managers;
using Assets.Scripts.Saves___Serialization.Progression.Achievements;
using UnityEngine;

public class UnlocksUi : MonoBehaviour
{
	private List<UnlockContainer> unlockContainers = new List<UnlockContainer>();

	public GameObject unlockContainerPrefab;

	public Transform contentParent;

	public ButtonNavigationSelectionOnly tabButtons;

	public TabGridNavigation tabGridNavigation;

	public GameObject exclChar;

	public GameObject exclWeapon;

	public GameObject exclTome;

	public GameObject exclItem;

	public GameObject exclHats;

	public GameObject[] exclamationMarks;

	private void Awake()
	{
		ButtonNavigationSelectionOnly buttonNavigationSelectionOnly = tabButtons;
		buttonNavigationSelectionOnly.A_ButtonSelected = (Action<int>)Delegate.Combine(buttonNavigationSelectionOnly.A_ButtonSelected, new Action<int>(OnTabSelected));
		UnlockContainer.A_RemovedAlert = (Action)Delegate.Combine(UnlockContainer.A_RemovedAlert, new Action(UpdateExclamationMarks));
		SaveManager.Instance.progression.menuMeta.hasVisitedUnlocks = true;
	}

	private void OnDestroy()
	{
		ButtonNavigationSelectionOnly buttonNavigationSelectionOnly = tabButtons;
		buttonNavigationSelectionOnly.A_ButtonSelected = (Action<int>)Delegate.Remove(buttonNavigationSelectionOnly.A_ButtonSelected, new Action<int>(OnTabSelected));
		UnlockContainer.A_RemovedAlert = (Action)Delegate.Remove(UnlockContainer.A_RemovedAlert, new Action(UpdateExclamationMarks));
	}

	private void OnEnable()
	{
		UpdateExclamationMarks();
	}

	public void FocusCharacterPurchase(CharacterData character)
	{
		tabButtons.ButtonPressed(0);
		foreach (UnlockContainer unlockContainer in unlockContainers)
		{
			if (unlockContainer.unlockable == character)
			{
				ButtonManager.ForceHoverButton(unlockContainer.GetComponent<MyButton>());
			}
		}
	}

	private void UpdateExclamationMarks()
	{
		bool active = false;
		bool active2 = false;
		bool active3 = false;
		bool active4 = false;
		bool active5 = false;
		foreach (string internalName in SaveManager.Instance.progression.newUnlockables)
		{
			if (!active)
			{
				active = DataManager.Instance.unsortedCharacterData.Any((CharacterData c) => c.GetInternalName() == internalName);
			}
			if (!active2)
			{
				active2 = DataManager.Instance.unsortedWeapons.Any((WeaponData w) => w.GetInternalName() == internalName);
			}
			if (!active3)
			{
				active3 = DataManager.Instance.unsortedTomes.Any((TomeData t) => t.GetInternalName() == internalName);
			}
			if (!active4)
			{
				active4 = DataManager.Instance.unsortedItems.Any((ItemData i) => i.GetInternalName() == internalName);
			}
			if (!active5)
			{
				active5 = DataManager.Instance.unsortedHats.Any((HatData i) => i.GetInternalName() == internalName);
			}
		}
		exclChar.SetActive(active);
		exclWeapon.SetActive(active2);
		exclTome.SetActive(active3);
		exclItem.SetActive(active4);
		exclHats.SetActive(active5);
	}

	private void OnTabSelected(int index)
	{
		switch (index)
		{
		case 0:
			Refresh(DataManager.Instance.unsortedCharacterData.Cast<UnlockableBase>().ToList());
			break;
		case 1:
			Refresh(DataManager.Instance.unsortedWeapons.Cast<UnlockableBase>().ToList());
			break;
		case 2:
			Refresh(DataManager.Instance.unsortedTomes.Cast<UnlockableBase>().ToList());
			break;
		case 3:
			Refresh(DataManager.Instance.unsortedItems.Cast<UnlockableBase>().ToList());
			break;
		case 4:
			Refresh(DataManager.Instance.unsortedHats.Cast<UnlockableBase>().ToList());
			break;
		}
	}

	private void Refresh(List<UnlockableBase> unlockables)
	{
		unlockables.Sort();
		if (unlockContainers.Count <= 0)
		{
			unlockContainers.Add(unlockContainerPrefab.GetComponent<UnlockContainer>());
		}
		foreach (UnlockContainer unlockContainer in unlockContainers)
		{
			unlockContainer.gameObject.SetActive(value: false);
		}
		int num = 0;
		for (int i = 0; i < unlockables.Count; i++)
		{
			if (unlockables[i].isEnabled && unlockables[i].showInUnlocks)
			{
				if (num >= unlockContainers.Count)
				{
					UnlockContainer component = UnityEngine.Object.Instantiate(unlockContainerPrefab, contentParent).GetComponent<UnlockContainer>();
					unlockContainers.Add(component);
				}
				unlockContainers[num].Set(unlockables[i]);
				unlockContainers[num].gameObject.SetActive(value: true);
				num++;
			}
		}
		tabGridNavigation.Set(tabButtons.GetSelectedButton());
	}
}

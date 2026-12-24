using System;
using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Menu.Shop;
using Assets.Scripts.UI.Localization;
using Assets.Scripts.Utility;
using Assets.Scripts._Data.MapsAndStages;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class MapStatsWindow : MonoBehaviour
{
	public TextMeshProUGUI t_mapSpecs;

	public SelectionGroupToggleSingle tierSelection;

	public SelectionGroupToggleSingle challengeSelection;

	public SelectionGroupToggleSingleButtonTier[] tierButtons;

	public MapSelectionUi mapSelectionUi;

	public MyButton btnChallenges;

	public GameObject newChallengesIndicator;

	private Dictionary<int, float> tierSilverMultipliers = new Dictionary<int, float>
	{
		{ 0, 1f },
		{ 1, 1.1f },
		{ 2, 1.2f }
	};

	private void Start()
	{
		Refresh();
	}

	private void Awake()
	{
		SelectionGroupToggleSingle selectionGroupToggleSingle = tierSelection;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Combine(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnInfoChanged));
		MapSelectionUi.A_RunConfigChanged = (Action<RunConfig>)Delegate.Combine(MapSelectionUi.A_RunConfigChanged, new Action<RunConfig>(OnRunConfigChanged));
		MapSelectionUi.A_MapSelected = (Action<SelectionGroupToggleSingleButton, MapData>)Delegate.Combine(MapSelectionUi.A_MapSelected, new Action<SelectionGroupToggleSingleButton, MapData>(OnMapSelected));
	}

	private void OnDestroy()
	{
		SelectionGroupToggleSingle selectionGroupToggleSingle = tierSelection;
		selectionGroupToggleSingle.A_ButtonSelected = (Action<SelectionGroupToggleSingleButton>)Delegate.Remove(selectionGroupToggleSingle.A_ButtonSelected, new Action<SelectionGroupToggleSingleButton>(OnInfoChanged));
		MapSelectionUi.A_RunConfigChanged = (Action<RunConfig>)Delegate.Remove(MapSelectionUi.A_RunConfigChanged, new Action<RunConfig>(OnRunConfigChanged));
		MapSelectionUi.A_MapSelected = (Action<SelectionGroupToggleSingleButton, MapData>)Delegate.Remove(MapSelectionUi.A_MapSelected, new Action<SelectionGroupToggleSingleButton, MapData>(OnMapSelected));
	}

	private void OnInfoChanged(SelectionGroupToggleSingleButton btn)
	{
		Refresh();
	}

	private void OnRunConfigChanged(RunConfig runConfig)
	{
		Refresh();
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton mapButton, MapData mapData)
	{
		List<Button> list = new List<Button>();
		SelectionGroupToggleSingleButtonTier[] array = tierButtons;
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i].GetButton());
		}
		list.Add(btnChallenges.GetButton());
		foreach (Button item in list)
		{
			Navigation navigation = item.navigation;
			navigation.selectOnLeft = mapButton.GetButton();
			item.navigation = navigation;
		}
	}

	public void RefreshTiers()
	{
		EMap eMap = mapSelectionUi.runConfig.mapData.eMap;
		int highestCompletedTier = SaveManager.Instance.progression.menuMeta.GetHighestCompletedTier(eMap);
		int num = ((eMap == EMap.Graveyard) ? 1 : 3);
		for (int i = 0; i < tierButtons.Length; i++)
		{
			tierButtons[i].CanSelect(i <= highestCompletedTier + 1);
			tierButtons[i].SetCompleted(i <= highestCompletedTier, mapSelectionUi.runConfig);
			tierButtons[i].gameObject.SetActive(i < num);
		}
		for (int j = 0; j < num; j++)
		{
			Navigation navigation = tierButtons[j].GetButton().navigation;
			if (j == num - 1)
			{
				navigation.selectOnDown = btnChallenges.GetButton();
				Navigation navigation2 = btnChallenges.GetButton().navigation;
				navigation2.selectOnUp = tierButtons[j].GetButton();
				btnChallenges.GetButton().navigation = navigation2;
			}
			else
			{
				navigation.selectOnDown = tierButtons[j + 1].GetButton();
			}
			tierButtons[j].GetButton().navigation = navigation;
		}
		tierSelection.FindButtons();
	}

	private void Refresh()
	{
		RefreshTiers();
		string text = "";
		int num = tierSelection.GetSelectedIndex() + 1;
		LocalizedString localizedStringReference = LocalizationUtility.GetLocalizedStringReference("ChallengesUi", "STAGES");
		text = text + localizedStringReference.GetLocalizedString(new Dictionary<string, string>
		{
			{
				"numStages",
				num.ToString()
			}
		}) + "\n";
		float silverMultiplier = mapSelectionUi.runConfig.GetSilverMultiplier();
		text = text + "<sprite name=silver> " + MyStringUtil.ShowOnlyDecimals(silverMultiplier) + "x " + LocalizationUtility.GetStatName(EStat.SilverIncreaseMultiplier) + "\n";
		if (mapSelectionUi.runConfig.challenge != null)
		{
			text = text + "<color=orange>" + mapSelectionUi.runConfig.challenge.GetDisplayName() + "</color>";
		}
		t_mapSpecs.text = text;
		btnChallenges.SetInteractableButKeepSelectionOn(SaveManager.Instance.progression.menuMeta.IsTierCompleted(mapSelectionUi.runConfig.mapData.eMap, tierSelection.GetSelectedIndex()));
		bool active = SaveManager.Instance.progression.menuMeta.mapsProgress.ContainsKey(mapSelectionUi.runConfig.mapData.eMap) && SaveManager.Instance.progression.menuMeta.mapsProgress[mapSelectionUi.runConfig.mapData.eMap].tierChallengeNotifications.Contains(tierSelection.GetSelectedIndex());
		newChallengesIndicator.SetActive(active);
	}
}

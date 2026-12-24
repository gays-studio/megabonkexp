using System;
using Assets.Scripts.Game.Other;
using Assets.Scripts.Managers;
using Assets.Scripts._Data.ShopItems;
using UnityEngine;

public class MapSelectionUi : Window
{
	public SelectionGroupToggleSingle mapSelectionGroup;

	public SelectionGroupToggleSingle tierSelectionGroup;

	public ChallengesUi challengesUi;

	private bool firstSelection = true;

	private SelectionGroupToggleSingleButton selectedBtn;

	private SelectionGroupToggleSingleButton mapBtn;

	public MapStatsWindow mapStatsWindow;

	public MapSelectionWindow mapButtonsWindow;

	public RunConfig runConfig = new RunConfig();

	public MyButton btnConfirm;

	public GameObject jukebox;

	public static Action<RunConfig> A_RunConfigChanged;

	public static Action<SelectionGroupToggleSingleButton, MapData> A_MapSelected;

	public MapData defaultMapData;

	private bool isSelectingMap = true;

	private bool newMapSelected = true;

	public static bool isTestFight;

	public static Action A_MapSelectionEnabled;

	private new void Awake()
	{
		base.Awake();
		mapSelectionGroup.A_ButtonSelected += OnMapSelected;
		tierSelectionGroup.A_ButtonSelected += OnTierSelected;
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		mapSelectionGroup.A_ButtonSelected -= OnMapSelected;
		tierSelectionGroup.A_ButtonSelected -= OnTierSelected;
	}

	public void Init()
	{
		if (SaveManager.Instance != null)
		{
			runConfig.mapData = DataManager.Instance.GetMap(SaveManager.Instance.progression.menuMeta.lastSelectedMap);
			runConfig.mapTierIndex = SaveManager.Instance.progression.menuMeta.GetLastSelectedTier(runConfig.mapData.eMap);
		}
		else
		{
			runConfig.mapData = defaultMapData;
		}
		tierSelectionGroup.FindButtons();
		tierSelectionGroup.startIndex = runConfig.mapTierIndex;
		mapButtonsWindow.InitButtons();
		mapSelectionGroup.FindButtons();
		mapSelectionGroup.startIndex = runConfig.mapData.unlockOrder;
		startBtn = mapSelectionGroup.GetButton(runConfig.mapData.unlockOrder);
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton btn)
	{
		isSelectingMap = true;
		bool flag = mapBtn == btn;
		if (!flag)
		{
			newMapSelected = true;
		}
		mapBtn = btn;
		MapData mapData = btn.GetComponent<MapEntry>().mapData;
		runConfig.mapData = mapData;
		mapStatsWindow.RefreshTiers();
		int lastSelectedTier = SaveManager.Instance.progression.menuMeta.GetLastSelectedTier(mapData.eMap);
		if (firstSelection)
		{
			firstSelection = false;
		}
		else
		{
			if (flag)
			{
				ButtonManager.ForceHoverButton(tierSelectionGroup.GetButton(lastSelectedTier));
			}
			tierSelectionGroup.ForceSelect(lastSelectedTier);
			isSelectingMap = false;
		}
		challengesUi.SetNone();
		SaveManager.Instance.progression.menuMeta.lastSelectedMap = mapData.eMap;
		SaveManager.Instance.SaveProgression();
		if (!flag)
		{
			newMapSelected = true;
		}
		A_MapSelected?.Invoke(btn, mapData);
		A_RunConfigChanged?.Invoke(runConfig);
	}

	private void OnTierSelected(SelectionGroupToggleSingleButton btn)
	{
		if (base.gameObject.activeInHierarchy && runConfig != null && !(btn == null))
		{
			int mapTierIndex = runConfig.mapTierIndex;
			runConfig.mapTierIndex = tierSelectionGroup.GetSelectedIndex();
			runConfig.stageData = runConfig.mapData.stages[runConfig.mapTierIndex];
			SaveManager.Instance.progression.menuMeta.SetTier(mapBtn.GetComponent<MapEntry>().mapData.eMap, tierSelectionGroup.GetSelectedIndex());
			if (mapTierIndex != tierSelectionGroup.GetSelectedIndex())
			{
				challengesUi.SetNone();
			}
			else if (!newMapSelected && !isSelectingMap)
			{
				ButtonManager.ForceHoverButton(btnConfirm);
			}
			newMapSelected = false;
			A_RunConfigChanged?.Invoke(runConfig);
		}
	}

	public void SetChallenge(ChallengeData challengeData)
	{
		runConfig.challenge = challengeData;
		A_RunConfigChanged?.Invoke(runConfig);
	}

	public void StartMap()
	{
		isTestFight = false;
		MapController.StartNewMap(runConfig);
	}

	public void StartBossFightTest()
	{
		isTestFight = true;
		runConfig.mapTierIndex = 2;
		runConfig.stageData = runConfig.mapData.stages[2];
		MapController.TestMap(runConfig);
		MapController.LoadFinalStage();
	}

	private new void OnDisable()
	{
		base.OnDisable();
		savedBtn = mapBtn;
		startBtn = savedBtn;
		alwaysUseStartBtn = true;
	}

	private new void OnEnable()
	{
		base.OnEnable();
		alwaysUseStartBtn = false;
		jukebox.SetActive(SaveManager.Instance.progression.HasShopItem(EShopItem.Boombox));
		A_MapSelectionEnabled?.Invoke();
	}
}

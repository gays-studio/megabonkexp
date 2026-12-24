using System;
using Assets.Scripts.Game.Other;
using Cpp2IlInjected;
using UnityEngine;

public class MapSelectionUi : Window
{
	public SelectionGroupToggleSingle mapSelectionGroup;

	public SelectionGroupToggleSingle tierSelectionGroup;

	public ChallengesUi challengesUi;

	private bool firstSelection;

	private SelectionGroupToggleSingleButton selectedBtn;

	private SelectionGroupToggleSingleButton mapBtn;

	public MapStatsWindow mapStatsWindow;

	public MapSelectionWindow mapButtonsWindow;

	public RunConfig runConfig;

	public MyButton btnConfirm;

	public GameObject jukebox;

	public static Action<RunConfig> A_RunConfigChanged;

	public static Action<SelectionGroupToggleSingleButton, MapData> A_MapSelected;

	public MapData defaultMapData;

	private bool isSelectingMap;

	private bool newMapSelected;

	public static bool isTestFight;

	public static Action A_MapSelectionEnabled;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AAA73) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AAC13) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Init()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A5B9A) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnMapSelected(SelectionGroupToggleSingleButton btn)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AB8D0) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private void OnTierSelected(SelectionGroupToggleSingleButton btn)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AC39E) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SetChallenge(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x23AA566) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	public void StartMap()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AC72D) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void StartBossFightTest()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AC7AD) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private new void OnDisable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AC85D) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	private new void OnEnable()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AC8A9) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public MapSelectionUi()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23AC9E3) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

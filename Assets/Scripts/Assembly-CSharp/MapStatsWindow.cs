using System.Collections.Generic;
using Assets.Scripts.Game.Other;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class MapStatsWindow : MonoBehaviour
{
	public TextMeshProUGUI t_mapSpecs;

	public SelectionGroupToggleSingle tierSelection;

	public SelectionGroupToggleSingle challengeSelection;

	public SelectionGroupToggleSingleButtonTier[] tierButtons;

	public MapSelectionUi mapSelectionUi;

	public MyButton btnChallenges;

	public GameObject newChallengesIndicator;

	private Dictionary<int, float> tierSilverMultipliers;

	private void Start()
	{
		Refresh();
	}

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B0719) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23B09C9) is corrupt (One of the arguments is null) and cannot be created as IL.");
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
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B0CC6) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void RefreshTiers()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23ABDD9) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23B001C) is corrupt (Mismatched instance parameter. Expecting an instance of SelectionGroupToggleSingle, actually {'this' (function parameter, type MapStatsWindow)}) and cannot be created as IL.");
	}

	public MapStatsWindow()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23B1336) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}

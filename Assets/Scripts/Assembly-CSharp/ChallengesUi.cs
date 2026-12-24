using System.Collections.Generic;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.Menu.Shop;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class ChallengesUi : Window
{
	public GameObject challengeButtonPrefab;

	public SelectionGroupToggleSingle challengesSelectionGroup;

	private List<SelectionGroupToggleSingleButtonChallenge> challengeButtons;

	public MapSelectionUi mapSelectionUi;

	public MyButton btn_confirm;

	private SelectionGroupToggleSingleButton hoverBtn;

	private Color completedColor;

	private Color notCompletedColor;

	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_stats;

	public TextMeshProUGUI t_description;

	public TextMeshProUGUI t_silver;

	public TextMeshProUGUI t_completed;

	public TextMeshProUGUI t_author;

	public TextMeshProUGUI t_header;

	public TextMeshProUGUI t_winCondition;

	public TextMeshProUGUI t_reward;

	public TextMeshProUGUI t_leaderboards;

	private new void Awake()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A711B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void Start()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A7347) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private new void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A751B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnChallengeHovered(SelectionGroupToggleSingleButtonChallenge btn)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A77D8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void UpdateStatsText(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A863B) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public static bool IsNegativeModifier(StatModifier statModifier)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A92B4) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private static bool IsOppositeStat(EStat stat)
	{
		throw new AnalysisFailedException("An action of type JumpIfGreaterThanAction at (0x23A9323) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void SetEmpty()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A7FE7) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void SetHidden(ChallengeData challengeData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A8199) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private new void OnEnable()
	{
		base.OnEnable();
		Refresh();
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23A9581) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void SetNone()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23AA29B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnChallengeSelected(SelectionGroupToggleSingleButton btn)
	{
		throw null;
	}

	public ChallengesUi()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23AA83C) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (1)) and cannot be created as IL.");
	}
}

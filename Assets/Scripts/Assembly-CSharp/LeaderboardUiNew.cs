using System.Collections.Generic;
using Assets.Scripts.Steam.LeaderboardsNew;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class LeaderboardUiNew : MonoBehaviour
{
	public GameObject lbPrefab;

	private List<LeaderboardEntryUi> leaderboardEntries;

	public GameObject buffering;

	public ButtonNavigationSelectionOnly leaderboardTypeButtons;

	private static int lastSelectedTypeIndex;

	public TextMeshProUGUI t_reset;

	private SteamLeaderboardNew leaderboard;

	private int numEntriesToShow;

	private bool isWeekly;

	private bool isGlobal;

	private void Awake()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A154E) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A17DE) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x23A1A8E) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Start()
	{
		TryInit();
	}

	private void OnLeaderboardReady(SteamLeaderboardNew leaderboardReady)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A1E74) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A1F29) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void OnLeaderboardTypeSelected(int index)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A1DF7) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public LeaderboardUiNew()
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x23A2366) is corrupt (Instance or field is null) and cannot be created as IL.");
	}
}

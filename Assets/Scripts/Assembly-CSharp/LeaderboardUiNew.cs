using System;
using System.Collections.Generic;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam;
using Assets.Scripts.Steam.LeaderboardsNew;
using Steamworks;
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

	private SteamLeaderboardNew leaderboard = SteamLeaderboardsManagerNew.leaderboardKillsWeekly;

	private int numEntriesToShow = 10;

	private bool isWeekly = true;

	private bool isGlobal = true;

	private void Awake()
	{
		SteamLeaderboardNew.A_LeaderboardReady = (Action<SteamLeaderboardNew>)Delegate.Combine(SteamLeaderboardNew.A_LeaderboardReady, new Action<SteamLeaderboardNew>(OnLeaderboardReady));
		SteamLeaderboardsManagerNew.A_CheatersUpdated = (Action)Delegate.Combine(SteamLeaderboardsManagerNew.A_CheatersUpdated, new Action(Refresh));
		leaderboardTypeButtons.A_ButtonSelected = (Action<int>)Delegate.Combine(leaderboardTypeButtons.A_ButtonSelected, new Action<int>(OnLeaderboardTypeSelected));
	}

	private void OnDestroy()
	{
		SteamLeaderboardNew.A_LeaderboardReady = (Action<SteamLeaderboardNew>)Delegate.Remove(SteamLeaderboardNew.A_LeaderboardReady, new Action<SteamLeaderboardNew>(OnLeaderboardReady));
		SteamLeaderboardsManagerNew.A_CheatersUpdated = (Action)Delegate.Remove(SteamLeaderboardsManagerNew.A_CheatersUpdated, new Action(Refresh));
		leaderboardTypeButtons.A_ButtonSelected = (Action<int>)Delegate.Remove(leaderboardTypeButtons.A_ButtonSelected, new Action<int>(OnLeaderboardTypeSelected));
	}

	private void TryInit()
	{
		if (leaderboardEntries != null)
		{
			return;
		}
		leaderboardEntries = new List<LeaderboardEntryUi>();
		leaderboardEntries.Add(lbPrefab.GetComponent<LeaderboardEntryUi>());
		for (int i = 0; i < numEntriesToShow - 1; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(lbPrefab, lbPrefab.transform.parent);
			leaderboardEntries.Add(gameObject.GetComponent<LeaderboardEntryUi>());
		}
		foreach (LeaderboardEntryUi leaderboardEntry in leaderboardEntries)
		{
			leaderboardEntry.gameObject.SetActive(value: false);
		}
		buffering.SetActive(value: true);
		OnLeaderboardTypeSelected(lastSelectedTypeIndex);
	}

	private void Start()
	{
		TryInit();
	}

	private void OnLeaderboardReady(SteamLeaderboardNew leaderboardReady)
	{
		if (leaderboardReady == leaderboard)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		TryInit();
		foreach (LeaderboardEntryUi leaderboardEntry in leaderboardEntries)
		{
			leaderboardEntry.gameObject.SetActive(value: false);
		}
		if (leaderboard == null || !leaderboard.IsReadyToDisplay())
		{
			return;
		}
		List<LeaderboardEntry> entriesKills = LeaderboardUtility.GetEntriesKills(isGlobal, isWeekly, numEntriesToShow);
		LeaderboardEntry localEntry = leaderboard.localEntry;
		Leaderboards.CanShowScore(entriesKills[0].leaderboardEntry.m_steamIDUser.m_SteamID, entriesKills[0].leaderboardEntry.m_nScore, entriesKills[0].details, out var _);
		SteamFriends.GetFriendPersonaName(entriesKills[0].leaderboardEntry.m_steamIDUser);
		bool flag = false;
		for (int i = 0; i < numEntriesToShow && i < entriesKills.Count; i++)
		{
			LeaderboardEntry leaderboardEntry2 = entriesKills[i];
			leaderboardEntries[i].Set(leaderboardEntry2, i);
			if (leaderboardEntry2.leaderboardEntry.m_steamIDUser.m_SteamID == SteamUser.GetSteamID().m_SteamID)
			{
				flag = true;
			}
			if (localEntry != null && !flag && i == numEntriesToShow - 1)
			{
				int rankIndex = (isGlobal ? localEntry.leaderboardEntry.m_nGlobalRank : leaderboard.localEntryRankFriends);
				leaderboardEntries[i].Set(localEntry, rankIndex);
				flag = true;
			}
		}
		buffering.gameObject.SetActive(value: false);
	}

	private void OnLeaderboardTypeSelected(int index)
	{
		switch (index)
		{
		case 0:
			isWeekly = true;
			isGlobal = true;
			t_reset.gameObject.SetActive(value: true);
			break;
		case 1:
			isWeekly = false;
			isGlobal = false;
			t_reset.gameObject.SetActive(value: false);
			break;
		}
		Refresh();
	}
}

using System;
using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam;
using Assets.Scripts.Utility;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardEntryUi : MyButton
{
	public RawImage playerIcon;

	public RawImage characterIcon;

	public TextMeshProUGUI playerName;

	public TextMeshProUGUI rank;

	public TextMeshProUGUI score;

	public RawImage localHighlight;

	public MaskableGraphic outlineColor;

	public Color colorDefault;

	public Color colorGold;

	public GameObject hoverOverlay;

	private LeaderboardEntry entry;

	private new void Awake()
	{
		SteamManager.A_PlayerInformationArrived = (Action<ulong>)Delegate.Combine(SteamManager.A_PlayerInformationArrived, new Action<ulong>(OnPlayerInformationArrived));
	}

	public override void StartHover()
	{
		hoverOverlay.SetActive(true);
		isHovering = true;
	}

	public override void StopHover()
	{
		hoverOverlay.SetActive(false);
		isHovering = false;
	}

	protected override void OnClick()
	{
	}

	private void OnDestroy()
	{
		SteamManager.A_PlayerInformationArrived = (Action<ulong>)Delegate.Remove(SteamManager.A_PlayerInformationArrived, new Action<ulong>(OnPlayerInformationArrived));
	}

	public void Set(LeaderboardEntry entry, int rankIndex, ELeaderboardCategory category = ELeaderboardCategory.Kills)
	{
		this.entry = entry;
		playerIcon.texture = null;
		base.gameObject.SetActive(true);
		rank.text = $"#{rankIndex + 1}";
		switch (category)
		{
		case ELeaderboardCategory.Kills:
			score.text = DamageNumbers.FormatDamageNumber(entry.leaderboardEntry.m_nScore, "0.00");
			break;
		case ELeaderboardCategory.Speedrun:
		{
			int num = entry.leaderboardEntry.m_nScore / 60000;
			int num2 = entry.leaderboardEntry.m_nScore / 1000 % 60;
			int num3 = entry.leaderboardEntry.m_nScore / 100 % 10;
			string text = $"{num:00}:{num2:00}.{num3}";
			score.text = text;
			score.text = text;
			break;
		}
		}
		string friendPersonaName = SteamFriends.GetFriendPersonaName(entry.leaderboardEntry.m_steamIDUser);
		playerName.text = ChatUtility.SanitizePlayerName(friendPersonaName);
		if (!SteamFriends.RequestUserInformation(entry.leaderboardEntry.m_steamIDUser, false))
		{
			LoadAvatar();
		}
		ECharacter character = entry.GetCharacter();
		characterIcon.texture = DataManager.Instance.GetCharacterData(character).GetIcon();
		localHighlight.gameObject.SetActive(entry.leaderboardEntry.m_steamIDUser.m_SteamID == SteamUser.GetSteamID().m_SteamID);
		if (outlineColor != null)
		{
			outlineColor.color = colorDefault;
			if (rankIndex == 0)
			{
				outlineColor.color = colorGold;
			}
		}
	}

	public void Clear()
	{
		base.gameObject.SetActive(false);
	}

	private void OnPlayerInformationArrived(ulong steamid)
	{
		if (entry != null && entry.leaderboardEntry.m_steamIDUser.m_SteamID == steamid)
		{
			LoadAvatar();
		}
	}

	private void LoadAvatar()
	{
		playerIcon.texture = SteamUtility.LoadAvatar(entry.leaderboardEntry.m_steamIDUser.m_SteamID);
	}
}

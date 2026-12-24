using Assets.Scripts.Menu.Shop.Leaderboards;
using Assets.Scripts.Steam;
using Cpp2IlInjected;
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
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A09F3) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public override void StartHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A0ABE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void StopHover()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A0AEE) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	protected override void OnClick()
	{
	}

	private void OnDestroy()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x23A0B93) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}

	public void Set(LeaderboardEntry entry, int rankIndex, ELeaderboardCategory category = ELeaderboardCategory.Kills)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A0CF4) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.UI.RawImage, actually {'this' (function parameter, type LeaderboardEntryUi)}) and cannot be created as IL.");
	}

	public void Clear()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23A1153) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void OnPlayerInformationArrived(ulong steamid)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A117B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void LoadAvatar()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23A111B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

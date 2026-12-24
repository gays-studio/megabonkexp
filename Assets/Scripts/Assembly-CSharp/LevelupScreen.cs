using System;
using Assets.Scripts.UI.InGame.Rewards;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class LevelupScreen : BaseEncounterWindow
{
	public static bool isLevelingUp;

	public GameObject window;

	public GameObject effects;

	public AudioSource audioLevel;

	public AudioSource audioShadyGuy;

	public GameObject button;

	public UpgradePicker upgradePicker;

	public UpgradeInventoryUI upgradeInventoryUi;

	public TextMeshProUGUI t_title;

	public TextMeshProUGUI t_description;

	public MyButtonOffersUtility b_skip;

	public MyButtonOffersUtility b_refresh;

	public MyButtonOffersUtility b_banish;

	public MyButtonNormal b_leave;

	public static Action A_LevelupEnabled;

	public static Action A_LevelUpClose;

	private int level;

	private int currentLevel;

	public Window windowScript;

	private static bool hasBanishes;

	private static bool hasRefreshes;

	private static bool hasSkips;

	private bool hasInitedThisStage;

	private EEncounter encounterType;

	public float refreshTime;

	private void TryInit()
	{
		throw new AnalysisFailedException("An action of type JumpIfNonZeroOrNonNullAction at (0x2380642) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void ShowLevelupScreen()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23807B3) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type LevelupScreen)}) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2381422) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type LevelupScreen)}) and cannot be created as IL.");
	}

	public void CloseLevelupScreen()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23813D4) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.InGame.Levelup.EncounterWindows, actually {'this' (function parameter, type LevelupScreen)}) and cannot be created as IL.");
	}

	public override void Open(EEncounter encounterType)
	{
		ShowLevelupScreen();
	}

	public override void OnClose()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2381544) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type LevelupScreen)}) and cannot be created as IL.");
	}

	public override void ChooseOffer(int index)
	{
	}

	public void Leave()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2381624) is corrupt (Mismatched instance parameter. Expecting an instance of Assets.Scripts.UI.InGame.Levelup.EncounterWindows, actually {'this' (function parameter, type LevelupScreen)}) and cannot be created as IL.");
	}

	public void Skip()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381677) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Refresh()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381C17) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StartBanish()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2382012) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void Banish()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2382307) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetSkips()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238197B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetRefreshes()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381EDB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetBanishes()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23821CB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetSkipsUsed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381A0B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private int GetRefreshesUsed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381F6B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetBanishesUsed()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238225B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void DecrementBanishes()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x238268B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void RefreshUtilityButtons()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2380DF8) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetShopToolPrice(int numUses)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2381A87) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private string GetMoaiText(int level)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2380D03) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}

	private string GetShadyGuyText()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2380D82) is corrupt (Couldn't get arguments, or actual count (-1) is not equal to expected count (2)) and cannot be created as IL.");
	}
}

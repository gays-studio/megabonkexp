using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.Inventory__Items__Pickups;
using Assets.Scripts.Inventory__Items__Pickups.Stats;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using Assets.Scripts._Data;
using Cpp2IlInjected;
using UnityEngine;

public class UpgradePicker : MonoBehaviour
{
	public UpgradeButton[] buttons;

	public LevelupScreen levelupScreen;

	private int numUpgrades;

	public TabsExplicitNavigation tabsExplicitNavigation;

	private EEncounter encounterType;

	public GameObject window;

	private float openedAtTime;

	public static Action A_ShadyGuyDone;

	private int moaiLuckMode;

	public GameObject banisModeOverlay;

	public float banishCooldownOverAtTime;

	public bool banishMode
	{
		[CompilerGenerated]
		get
		{
			throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2385B83) is corrupt (Return value is missing) and cannot be created as IL.");
		}
		[CompilerGenerated]
		private set
		{
		}
	}

	public void ShuffleUpgrades(EEncounter encounterType)
	{
		throw new AnalysisFailedException("An action of type ImmediateToFieldAction at (0x2384CC9) is corrupt (Instance or field is null) and cannot be created as IL.");
	}

	public void SetMoaiLuck(int luckMode)
	{
	}

	private void KeyboardInput()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2385117) is corrupt (Mismatched instance parameter. Expecting an instance of UnityEngine.GameObject, actually {'this' (function parameter, type UpgradePicker)}) and cannot be created as IL.");
	}

	public void SelectUpgrade(IUpgradable upgradable, List<StatModifier> upgradeOffer, UpgradeButton btn, ERarity rarity)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23835DF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public static void AutoSelectUpgrade()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x23854B0) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public void SelectItem(ItemData itemData)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x23838CF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public int GetNumUpgrades()
	{
		throw new AnalysisFailedException("An action of type ReturnFromFunctionAction at (0x2385B73) is corrupt (Return value is missing) and cannot be created as IL.");
	}

	public void StartBanishMode()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2385BAB) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	private void Banish()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2385B58) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public void StopBanishMode()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2385319) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2385BFF) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}
}

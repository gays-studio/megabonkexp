using System.Collections.Generic;
using Assets.Scripts.UI.InGame.Rewards;
using Assets.Scripts.UI.Menu.Windows;
using Cpp2IlInjected;
using TMPro;
using UnityEngine;

public class EncounterUi : BaseEncounterWindow
{
	public TextMeshProUGUI t_name;

	public TextMeshProUGUI t_description;

	public GameObject b_generic;

	private List<EncounterButton> genericButtons;

	private List<EncounterButton> rarityButtons;

	public GameObject particles;

	public TabsExplicitNavigation tabsExplicitNavigation;

	private EncounterOffer[] offers;

	private float openedAtTime;

	private int rebuildAfterFrames;

	private bool needRebuild;

	public override void Open(EEncounter encounterType)
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2389636) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void Update()
	{
		KeyboardInput();
	}

	private void KeyboardInput()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2389D99) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	private void LateUpdate()
	{
		throw new AnalysisFailedException("An action of type AddConstantToRegAction at (0x2389E87) is corrupt (Local being added to is null / doesn't have a type) and cannot be created as IL.");
	}

	private void HideButtons()
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2389B29) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public override void OnClose()
	{
		throw new AnalysisFailedException("An action of type CallManagedFunctionAction at (0x2389ED6) is corrupt (Returned local is null but non-void) and cannot be created as IL.");
	}

	public override void ChooseOffer(int index)
	{
		throw new AnalysisFailedException("An action of type JumpIfZeroOrNullAction at (0x2389F4B) is corrupt (One of the arguments is null) and cannot be created as IL.");
	}

	public EncounterUi()
	{
		throw new AnalysisFailedException("An action of type AllocateInstanceAction at (0x2389FED) is corrupt (Local being returned, or type being allocated, couldn't be determined.) and cannot be created as IL.");
	}
}
